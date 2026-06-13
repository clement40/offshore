namespace Offshore.Api.Models;

public class NotificationPreferences
{
    public bool EmailEnabled { get; set; } = true;
    public bool PushEnabled { get; set; } = false;
    public float MinScore { get; set; } = 3.5f;
}
