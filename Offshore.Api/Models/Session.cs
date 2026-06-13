namespace Offshore.Api.Models;

public class Session
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int SpotId { get; set; }
    public Spot Spot { get; set; } = null!;
    public DateOnly SessionDate { get; set; }
    public TimeOnly? StartTime { get; set; }
    public TimeOnly? EndTime { get; set; }
    public double PredictedScore { get; set; }
    public double RealScore { get; set; }
    public string? Comment { get; set; }
    public ConditionsSnapshot ConditionsSnapshot { get; set; } = new();
}
