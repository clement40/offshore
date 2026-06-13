namespace Offshore.Api.Models;

public class ScoreAdjustment
{
    public int Id { get; set; }
    public int SpotId { get; set; }
    public Spot Spot { get; set; } = null!;
    public ConditionsPattern ConditionsPattern { get; set; } = new();
    public double AdjustmentFactor { get; set; }
    public int SampleCount { get; set; }
    public DateTime LastUpdated { get; set; }
}
