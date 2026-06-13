namespace Offshore.Api.Models;

/// <summary>
/// Tranches de conditions discrétisées : houle (0-1m / 1-2m / 2-3m / 3m+)
/// et vent (0-15 / 15-30 / 30+ km/h).
/// Sert de clé de lookup dans ScoreAdjustments.
/// </summary>
public class ConditionsPattern
{
    public string SwellBracket { get; set; } = "";
    public string WindBracket { get; set; } = "";
}
