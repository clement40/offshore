namespace Offshore.Api.Models;

/// <summary>
/// Tous les seuils et poids du calcul de score sont regroupés ici.
/// Pour adapter le scoring, il suffit de modifier ces valeurs — aucune
/// logique n'est dispersée ailleurs.
///
/// Échelle finale : 0 à 3.
///   0 = nul (flat ou conditions détruites par le vent)
///   1 = un peu de surf mais pas propre
///   2 = vagues correctes à sympas
///   3 = exceptionnel (rare)
/// </summary>
public class ScoringParameters
{
    /// <summary>Jeu de paramètres par défaut (côte basque / landaise).</summary>
    public static ScoringParameters Default { get; } = new();

    // --- Houle : hauteur ---

    /// <summary>En dessous de ce seuil (m), le spot est flat → score 0 direct.</summary>
    public double FlatThresholdMeters { get; init; } = 0.3;

    /// <summary>
    /// Courbe de qualité de la hauteur de houle : (hauteur en m, qualité 0..1).
    /// Idéal autour de 1.5–2.5 m ; en dessous c'est petit, au-dessus ça ferme.
    /// Interpolée linéairement entre les points.
    /// </summary>
    public (double Height, double Quality)[] SwellHeightCurve { get; init; } =
    [
        (0.3, 0.15), // flat = déjà coupé avant, mais garde une qualité faible
        (0.5, 0.35), // petit : jamais 3 étoiles même conditions parfaites
        (0.8, 0.72), // correct : 3 étoiles possible avec longue période offshore
        (1.0, 0.92), // bonne taille : 3 étoiles accessible dès 10s + offshore
        (1.5, 1.00), // idéal
        (2.5, 1.00), // idéal
        (3.5, 0.80), // commence à fermer
        (5.0, 0.55), // gros : dangereux / sections
    ];

    // --- Houle : période ---

    /// <summary>
    /// Courbe de qualité de la période : (période en s, qualité 0..1).
    /// &lt; 8 s = clapot / windswell, &gt; 12 s = houle longue et puissante.
    /// </summary>
    public (double Period, double Quality)[] SwellPeriodCurve { get; init; } =
    [
        (5,  0.20),
        (7,  0.40),
        (9,  0.60),
        (11, 0.80),
        (13, 1.00),
    ];

    // --- Vent : direction ---

    /// <summary>Écart (deg) à l'axe offshore en dessous duquel le vent est jugé pleinement offshore.</summary>
    public double OffshoreConeDegrees { get; init; } = 60;

    /// <summary>Écart (deg) à l'axe offshore au-delà duquel le vent est jugé pleinement onshore.</summary>
    public double OnshoreConeDegrees { get; init; } = 120;

    // --- Vent : vitesse ---

    /// <summary>Vent onshore à cette vitesse (km/h) → surface entièrement détruite (facteur 0).</summary>
    public double BlownOutWindKmh { get; init; } = 30;

    /// <summary>Au-delà de cette vitesse (km/h), même offshore le vent commence à gêner.</summary>
    public double StrongOffshoreKmh { get; init; } = 45;

    // --- Pondération des composantes houle ---

    public double SwellHeightWeight { get; init; } = 0.65;
    public double SwellPeriodWeight { get; init; } = 0.35;

    // --- Échelle finale ---

    /// <summary>Score maximum. Échelle 0..3.</summary>
    public double MaxScore { get; init; } = 3.0;
}
