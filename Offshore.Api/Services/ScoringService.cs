using Offshore.Api.Models;

namespace Offshore.Api.Services;

/// <summary>Orientation du vent par rapport au spot.</summary>
public enum WindOrientation
{
    Offshore,   // vent de terre : groome la vague
    SideShore,  // vent de travers
    Onshore     // vent de mer : détruit la vague
}

/// <summary>Détail du calcul de score, composante par composante.</summary>
public record ScoreDetails(
    double SwellScore,          // qualité houle 0..1
    double PeriodScore,         // qualité période 0..1
    double WindScore,           // facteur vent 0..1
    bool IsOffshore,
    WindOrientation WindOrientation,
    double FinalScore           // score final 0..3 (entier)
);

/// <summary>
/// Toute la logique de scoring surf. Pure et sans état : les seuils et poids
/// viennent de <see cref="ScoringParameters"/>, donc le calcul s'adapte en
/// modifiant uniquement les paramètres.
///
/// Modèle : une qualité de base (houle + période) est multipliée par un facteur
/// de vent qui dépend de la vitesse ET de la direction. Un vent onshore fort
/// ramène le facteur à ~0, donc le score à 0, quelle que soit la houle.
/// </summary>
public static class ScoringService
{
    /// <summary>Calcule le score final (0..3). Raccourci sur <see cref="GetScoreDetails"/>.</summary>
    public static double Calculate(
        double swellHeight, double swellPeriod,
        double windSpeed, double windDirection,
        IEnumerable<string> spotIdealOrientations,
        double adjustmentFactor = 0.0, double confidence = 0.0,
        ScoringParameters? parameters = null)
        => GetScoreDetails(swellHeight, swellPeriod, windSpeed, windDirection,
            spotIdealOrientations, adjustmentFactor, confidence, parameters).FinalScore;

    /// <summary>Calcule le score et retourne le détail de chaque composante.</summary>
    public static ScoreDetails GetScoreDetails(
        double swellHeight, double swellPeriod,
        double windSpeed, double windDirection,
        IEnumerable<string> spotIdealOrientations,
        double adjustmentFactor = 0.0, double confidence = 0.0,
        ScoringParameters? parameters = null)
    {
        var p = parameters ?? ScoringParameters.Default;

        var (windScore, orientation) = EvaluateWind(windSpeed, windDirection, spotIdealOrientations, p);
        bool isOffshore = orientation == WindOrientation.Offshore;

        // Pas de vague exploitable → score nul direct
        if (swellHeight < p.FlatThresholdMeters)
            return new ScoreDetails(0, 0, Math.Round(windScore, 2), isOffshore, orientation, 0);

        double swellScore  = InterpolateCurve(p.SwellHeightCurve, swellHeight);
        double periodScore = InterpolateCurve(p.SwellPeriodCurve, swellPeriod);

        double baseQuality = swellScore * p.SwellHeightWeight + periodScore * p.SwellPeriodWeight;

        // Multiplicatif : un vent onshore fort (windScore ≈ 0) annule tout.
        double final = baseQuality * windScore * p.MaxScore;

        // Ajustement appris (pondéré par la confiance), en points de score
        final += adjustmentFactor * confidence;

        final = Math.Clamp(final, 0.0, p.MaxScore);

        return new ScoreDetails(
            Math.Round(swellScore, 2),
            Math.Round(periodScore, 2),
            Math.Round(windScore, 2),
            isOffshore,
            orientation,
            Math.Round(final, 0));
    }

    /// <summary>
    /// Évalue le vent : combine direction (offshore/onshore via les orientations
    /// du spot) et vitesse en un facteur 0..1.
    /// </summary>
    private static (double WindScore, WindOrientation Orientation) EvaluateWind(
        double windSpeed, double windDirection, IEnumerable<string> orientations, ScoringParameters p)
    {
        double spotFacing = OrientationToDegrees(orientations);   // direction que regarde le spot
        double offshoreDir = (spotFacing + 180) % 360;            // vent de terre = offshore idéal
        double delta = AngularDistance(windDirection, offshoreDir); // 0 = pur offshore, 180 = pur onshore

        // dirQuality : 1 = offshore, 0 = onshore, interpolé entre les deux cônes
        double dirQuality;
        WindOrientation orientation;
        if (delta <= p.OffshoreConeDegrees)
        {
            dirQuality = 1.0;
            orientation = WindOrientation.Offshore;
        }
        else if (delta >= p.OnshoreConeDegrees)
        {
            dirQuality = 0.0;
            orientation = WindOrientation.Onshore;
        }
        else
        {
            dirQuality = 1.0 - (delta - p.OffshoreConeDegrees) / (p.OnshoreConeDegrees - p.OffshoreConeDegrees);
            orientation = WindOrientation.SideShore;
        }

        // Facteur si le vent était purement onshore : calme = glassy (1), monte → 0
        double onshoreFactor = Math.Clamp(1.0 - windSpeed / p.BlownOutWindKmh, 0.0, 1.0);

        // Facteur si le vent était purement offshore : groome la vague ; très fort = légère gêne
        double offshoreFactor = windSpeed <= p.StrongOffshoreKmh
            ? 1.0
            : Math.Clamp(1.0 - (windSpeed - p.StrongOffshoreKmh) / 60.0, 0.6, 1.0);

        // Interpolation entre les deux selon la qualité de direction
        double windScore = onshoreFactor + dirQuality * (offshoreFactor - onshoreFactor);
        return (Math.Clamp(windScore, 0.0, 1.0), orientation);
    }

    /// <summary>Interpolation linéaire sur une courbe (x, qualité) triée par x croissant.</summary>
    private static double InterpolateCurve((double X, double Quality)[] curve, double x)
    {
        if (x <= curve[0].X) return curve[0].Quality;
        if (x >= curve[^1].X) return curve[^1].Quality;

        for (int i = 1; i < curve.Length; i++)
        {
            if (x <= curve[i].X)
            {
                var (x0, q0) = curve[i - 1];
                var (x1, q1) = curve[i];
                double t = (x - x0) / (x1 - x0);
                return q0 + t * (q1 - q0);
            }
        }
        return curve[^1].Quality;
    }

    private static readonly Dictionary<string, double> CardinalDegrees = new(StringComparer.OrdinalIgnoreCase)
    {
        ["N"] = 0,    ["NNE"] = 22.5, ["NE"] = 45,  ["ENE"] = 67.5,
        ["E"] = 90,   ["ESE"] = 112.5,["SE"] = 135, ["SSE"] = 157.5,
        ["S"] = 180,  ["SSW"] = 202.5,["SW"] = 225, ["WSW"] = 247.5,
        ["W"] = 270,  ["WNW"] = 292.5,["NW"] = 315, ["NNW"] = 337.5,
    };

    /// <summary>
    /// Convertit les orientations cardinales du spot en un cap moyen (deg),
    /// via moyenne circulaire pour gérer l'enroulement 359°/0°.
    /// </summary>
    private static double OrientationToDegrees(IEnumerable<string> orientations)
    {
        var rads = orientations
            .Select(o => o?.Trim() ?? string.Empty)
            .Where(CardinalDegrees.ContainsKey)
            .Select(o => CardinalDegrees[o] * Math.PI / 180.0)
            .ToList();

        if (rads.Count == 0) return 270; // défaut : face ouest (Atlantique)

        double sin = rads.Average(Math.Sin);
        double cos = rads.Average(Math.Cos);
        double avg = Math.Atan2(sin, cos) * 180.0 / Math.PI;
        return avg < 0 ? avg + 360 : avg;
    }

    /// <summary>Plus petit écart angulaire entre deux caps (0..180).</summary>
    private static double AngularDistance(double a, double b)
    {
        double d = Math.Abs(a - b) % 360;
        return d > 180 ? 360 - d : d;
    }
}
