namespace Offshore.Api.Models;

public class UserSpot
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int SpotId { get; set; }
    public Spot Spot { get; set; } = null!;
    // Seuil de score minimum pour déclencher une notification sur ce spot
    public float NotificationThreshold { get; set; } = 3.5f;
}
