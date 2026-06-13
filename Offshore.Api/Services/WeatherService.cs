using System.Globalization;
using System.Text.Json.Serialization;

namespace Offshore.Api.Services;

public record HourlyPoint(int Hour, double SwellHeight, double SwellPeriod, double WindSpeed, double WindDirection);

public record WeatherData(
    double SwellHeight,
    double SwellPeriod,
    double SwellDirection,
    double WindSpeed,
    double WindDirection
);

public class WeatherService(HttpClient http)
{
    private const string MarineBase = "https://marine-api.open-meteo.com/v1/marine";
    private const string ForecastBase = "https://api.open-meteo.com/v1/forecast";

    public async Task<WeatherData> FetchAsync(double latitude, double longitude)
    {
        // Invariant culture obligatoire : évite "43,6647" sur locales françaises
        var lat = latitude.ToString(CultureInfo.InvariantCulture);
        var lon = longitude.ToString(CultureInfo.InvariantCulture);
        const string tz = "Europe%2FParis";

        var marineTask = http.GetFromJsonAsync<HourlyResponse>(
            $"{MarineBase}?latitude={lat}&longitude={lon}" +
            $"&hourly=wave_height,wave_period,wave_direction&forecast_days=1&timezone={tz}");

        var windTask = http.GetFromJsonAsync<HourlyResponse>(
            $"{ForecastBase}?latitude={lat}&longitude={lon}" +
            $"&hourly=wind_speed_10m,wind_direction_10m&forecast_days=1&timezone={tz}");

        await Task.WhenAll(marineTask, windTask);

        var marine = marineTask.Result ?? throw new InvalidOperationException("Réponse marine vide");
        var wind   = windTask.Result   ?? throw new InvalidOperationException("Réponse forecast vide");

        // Moyenne des heures de surf (6h-22h) — personne ne surfe la nuit
        var dayHours = Enumerable.Range(6, 17).ToArray(); // 6..22

        static double Avg(List<double> list, int[] indices) =>
            indices.Select(i => list.ElementAtOrDefault(i)).Average();

        // Direction vent : moyenne circulaire pour éviter l'artefact 359°/1°
        static double AvgCircular(List<double> list, int[] indices)
        {
            var rads = indices.Select(i => list.ElementAtOrDefault(i) * Math.PI / 180.0);
            var sinAvg = rads.Average(Math.Sin);
            var cosAvg = rads.Average(Math.Cos);
            var avg = Math.Atan2(sinAvg, cosAvg) * 180.0 / Math.PI;
            return avg < 0 ? avg + 360 : avg;
        }

        return new WeatherData(
            SwellHeight:    Avg(marine.Hourly.WaveHeight,    dayHours),
            SwellPeriod:    Avg(marine.Hourly.WavePeriod,    dayHours),
            SwellDirection: AvgCircular(marine.Hourly.WaveDirection, dayHours),
            WindSpeed:      Avg(wind.Hourly.WindSpeed10m,    dayHours),
            WindDirection:  AvgCircular(wind.Hourly.WindDirection10m, dayHours)
        );
    }

    public async Task<List<HourlyPoint>> FetchHourlyAsync(double latitude, double longitude)
    {
        var days = await FetchMultiDayHourlyAsync(latitude, longitude, 1);
        return days[0];
    }

    // Retourne les créneaux 6h-22h (pas de 2h) pour chaque jour sur `days` jours
    public async Task<List<List<HourlyPoint>>> FetchMultiDayHourlyAsync(double latitude, double longitude, int days = 5)
    {
        var lat = latitude.ToString(CultureInfo.InvariantCulture);
        var lon = longitude.ToString(CultureInfo.InvariantCulture);
        const string tz = "Europe%2FParis";

        var marineTask = http.GetFromJsonAsync<HourlyResponse>(
            $"{MarineBase}?latitude={lat}&longitude={lon}" +
            $"&hourly=wave_height,wave_period,wave_direction&forecast_days={days}&timezone={tz}");

        var windTask = http.GetFromJsonAsync<HourlyResponse>(
            $"{ForecastBase}?latitude={lat}&longitude={lon}" +
            $"&hourly=wind_speed_10m,wind_direction_10m&forecast_days={days}&timezone={tz}");

        await Task.WhenAll(marineTask, windTask);

        var marine = marineTask.Result ?? throw new InvalidOperationException("Réponse marine vide");
        var wind   = windTask.Result   ?? throw new InvalidOperationException("Réponse forecast vide");

        var targetHours = new[] { 6, 8, 10, 12, 14, 16, 18, 20, 22 };
        var result = new List<List<HourlyPoint>>();

        for (int d = 0; d < days; d++)
        {
            var slots = targetHours.Select(h =>
            {
                int idx = d * 24 + h;
                return new HourlyPoint(
                    h,
                    marine.Hourly.WaveHeight.ElementAtOrDefault(idx),
                    marine.Hourly.WavePeriod.ElementAtOrDefault(idx),
                    wind.Hourly.WindSpeed10m.ElementAtOrDefault(idx),
                    wind.Hourly.WindDirection10m.ElementAtOrDefault(idx)
                );
            }).ToList();
            result.Add(slots);
        }

        return result;
    }

    // --- DTOs internes Open-Meteo ---

    private class HourlyResponse
    {
        [JsonPropertyName("hourly")]
        public HourlyData Hourly { get; set; } = new();
    }

    private class HourlyData
    {
        [JsonPropertyName("wave_height")]
        public List<double> WaveHeight { get; set; } = [];

        [JsonPropertyName("wave_period")]
        public List<double> WavePeriod { get; set; } = [];

        [JsonPropertyName("wave_direction")]
        public List<double> WaveDirection { get; set; } = [];

        [JsonPropertyName("wind_speed_10m")]
        public List<double> WindSpeed10m { get; set; } = [];

        [JsonPropertyName("wind_direction_10m")]
        public List<double> WindDirection10m { get; set; } = [];
    }
}
