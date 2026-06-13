namespace Offshore.Api.Models;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string ClerkId { get; set; } = string.Empty;
    public NotificationPreferences NotificationPreferences { get; set; } = new();
    public ICollection<UserSpot> UserSpots { get; set; } = new List<UserSpot>();
}
