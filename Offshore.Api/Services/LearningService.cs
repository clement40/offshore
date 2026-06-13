using Microsoft.EntityFrameworkCore;
using Offshore.Api.Data;
using Offshore.Api.Models;

namespace Offshore.Api.Services;

public class LearningService(AppDbContext db)
{
    private const double MaxConfidenceSamples = 10.0;

    /// <summary>
    /// Met à jour le ScoreAdjustment pour le spot + pattern de la session.
    /// L'ajustement est une moyenne glissante de (RealScore - PredictedScore).
    /// </summary>
    public async Task LearnFromSessionAsync(Session session)
    {
        var pattern = GetPattern(session.ConditionsSnapshot.SwellHeight, session.ConditionsSnapshot.WindSpeed);
        var delta = session.RealScore - session.PredictedScore;

        var adjustment = await db.ScoreAdjustments
            .FirstOrDefaultAsync(a =>
                a.SpotId == session.SpotId &&
                a.ConditionsPattern.SwellBracket == pattern.SwellBracket &&
                a.ConditionsPattern.WindBracket == pattern.WindBracket);

        if (adjustment is null)
        {
            db.ScoreAdjustments.Add(new ScoreAdjustment
            {
                SpotId = session.SpotId,
                ConditionsPattern = pattern,
                AdjustmentFactor = delta,
                SampleCount = 1,
                LastUpdated = DateTime.UtcNow
            });
        }
        else
        {
            // Moyenne pondérée : les nouvelles sessions ont le même poids que les anciennes
            var newCount = adjustment.SampleCount + 1;
            adjustment.AdjustmentFactor = (adjustment.AdjustmentFactor * adjustment.SampleCount + delta) / newCount;
            adjustment.SampleCount = newCount;
            adjustment.LastUpdated = DateTime.UtcNow;
        }

        await db.SaveChangesAsync();
    }

    /// <summary>
    /// Retourne l'ajustement et la confiance (0.0–1.0) pour un spot + conditions donnés.
    /// Confiance = SampleCount / 10, plafonnée à 1.0.
    /// </summary>
    public async Task<(double Factor, double Confidence)> GetAdjustmentAsync(int spotId, double swellHeight, double windSpeed)
    {
        var pattern = GetPattern(swellHeight, windSpeed);

        var adjustment = await db.ScoreAdjustments
            .FirstOrDefaultAsync(a =>
                a.SpotId == spotId &&
                a.ConditionsPattern.SwellBracket == pattern.SwellBracket &&
                a.ConditionsPattern.WindBracket == pattern.WindBracket);

        if (adjustment is null)
            return (0.0, 0.0);

        var confidence = Math.Min(1.0, adjustment.SampleCount / MaxConfidenceSamples);
        return (adjustment.AdjustmentFactor, confidence);
    }

    public static ConditionsPattern GetPattern(double swellHeight, double windSpeed) => new()
    {
        SwellBracket = swellHeight switch
        {
            < 1.0 => "0-1m",
            < 2.0 => "1-2m",
            < 3.0 => "2-3m",
            _     => "3m+"
        },
        WindBracket = windSpeed switch
        {
            < 15 => "0-15",
            < 30 => "15-30",
            _    => "30+"
        }
    };
}
