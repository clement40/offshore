using Microsoft.EntityFrameworkCore;
using Offshore.Api.Data;
using Offshore.Api.DTOs;
using Offshore.Api.Models;

namespace Offshore.Api.Services;

public class ConditionsService(AppDbContext db, WeatherService weather, LearningService learning)
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromHours(1);

    /// <summary>
    /// Retourne les conditions du spot, depuis le cache si fraîches,
    /// sinon rafraîchit depuis Open-Meteo.
    /// Retourne null si le spot n'existe pas.
    /// </summary>
    public async Task<Conditions?> GetConditionsAsync(int spotId)
    {
        var spot = await db.Spots.FindAsync(spotId);
        if (spot is null) return null;

        return await GetOrRefreshAsync(spot);
    }

    /// <summary>
    /// Comme <see cref="GetConditionsAsync"/> mais retourne aussi le détail
    /// du scoring (composantes houle / période / vent, orientation).
    /// </summary>
    public async Task<(Conditions Conditions, ScoreDetails Details)?> GetConditionsWithDetailsAsync(int spotId)
    {
        var spot = await db.Spots.FindAsync(spotId);
        if (spot is null) return null;

        var conditions = await GetOrRefreshAsync(spot);
        var (adj, conf) = await learning.GetAdjustmentAsync(spot.Id, conditions.SwellHeight, conditions.WindSpeed);
        var details = ScoringService.GetScoreDetails(
            conditions.SwellHeight, conditions.SwellPeriod,
            conditions.WindSpeed, conditions.WindDirection,
            spot.IdealOrientations, adj, conf);

        return (conditions, details);
    }

    private async Task<Conditions> GetOrRefreshAsync(Spot spot)
    {
        var existing = await db.Conditions.FirstOrDefaultAsync(c => c.SpotId == spot.Id);

        if (existing is not null && existing.FetchedAt > DateTime.UtcNow - CacheDuration)
            return existing;

        return await RefreshAsync(spot, existing);
    }

    /// <summary>
    /// Force le rafraîchissement des conditions pour un spot.
    /// Utilisé par le background service.
    /// </summary>
    public async Task RefreshForSpotAsync(Spot spot)
    {
        var existing = await db.Conditions.FirstOrDefaultAsync(c => c.SpotId == spot.Id);
        await RefreshAsync(spot, existing);
    }

    public async Task<List<DayForecast>?> GetMultiDayForecastAsync(int spotId, int days = 5)
    {
        var spot = await db.Spots.FindAsync(spotId);
        if (spot is null) return null;

        var multiDay = await weather.FetchMultiDayHourlyAsync(spot.Latitude, spot.Longitude, days);

        var today = GetParisDate();
        var result = new List<DayForecast>();

        for (int d = 0; d < multiDay.Count; d++)
        {
            var date = today.AddDays(d).ToString("yyyy-MM-dd");
            var slots = new List<ForecastSlot>();
            foreach (var h in multiDay[d])
            {
                var (adj, conf) = await learning.GetAdjustmentAsync(spotId, h.SwellHeight, h.WindSpeed);
                var score = ScoringService.Calculate(h.SwellHeight, h.SwellPeriod, h.WindSpeed, h.WindDirection, spot.IdealOrientations, adj, conf);
                slots.Add(new ForecastSlot(h.Hour, h.SwellHeight, h.SwellPeriod, h.WindSpeed, h.WindDirection, score));
            }
            var maxScore = slots.Count > 0 ? (int)slots.Max(s => s.Score) : 1;
            result.Add(new DayForecast(date, maxScore, slots));
        }

        return result;
    }

    private static DateOnly GetParisDate()
    {
        try
        {
            var id = OperatingSystem.IsWindows() ? "Romance Standard Time" : "Europe/Paris";
            var tz = TimeZoneInfo.FindSystemTimeZoneById(id);
            return DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz));
        }
        catch
        {
            return DateOnly.FromDateTime(DateTime.UtcNow.AddHours(2));
        }
    }

    public async Task<List<ForecastSlot>?> GetForecastAsync(int spotId)
    {
        var spot = await db.Spots.FindAsync(spotId);
        if (spot is null) return null;

        var hourly = await weather.FetchHourlyAsync(spot.Latitude, spot.Longitude);

        var result = new List<ForecastSlot>();
        foreach (var h in hourly)
        {
            var (adj, conf) = await learning.GetAdjustmentAsync(spotId, h.SwellHeight, h.WindSpeed);
            var score = ScoringService.Calculate(h.SwellHeight, h.SwellPeriod, h.WindSpeed, h.WindDirection, spot.IdealOrientations, adj, conf);
            result.Add(new ForecastSlot(h.Hour, h.SwellHeight, h.SwellPeriod, h.WindSpeed, h.WindDirection, score));
        }
        return result;
    }

    private async Task<Conditions> RefreshAsync(Spot spot, Conditions? existing)
    {
        var data = await weather.FetchAsync(spot.Latitude, spot.Longitude);
        var (adjFactor, confidence) = await learning.GetAdjustmentAsync(spot.Id, data.SwellHeight, data.WindSpeed);
        var score = ScoringService.Calculate(data.SwellHeight, data.SwellPeriod, data.WindSpeed, data.WindDirection, spot.IdealOrientations, adjFactor, confidence);

        if (existing is null)
        {
            existing = new Conditions { SpotId = spot.Id };
            db.Conditions.Add(existing);
        }

        existing.FetchedAt = DateTime.UtcNow;
        existing.SwellHeight = data.SwellHeight;
        existing.SwellPeriod = data.SwellPeriod;
        existing.SwellDirection = data.SwellDirection;
        existing.WindSpeed = data.WindSpeed;
        existing.WindDirection = data.WindDirection;
        existing.TideLevel = 0;
        existing.Score = score;

        await db.SaveChangesAsync();
        return existing;
    }
}
