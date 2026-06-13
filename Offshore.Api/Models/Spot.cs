namespace Offshore.Api.Models;

public class Spot
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public BreakType BreakType { get; set; }
    public string[] IdealOrientations { get; set; } = Array.Empty<string>();
    public ICollection<UserSpot> UserSpots { get; set; } = new List<UserSpot>();
}

public enum BreakType
{
    Beach,
    Reef,
    Point
}
