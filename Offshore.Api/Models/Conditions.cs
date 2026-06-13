namespace Offshore.Api.Models;

public class Conditions
{
    public int Id { get; set; }
    public int SpotId { get; set; }
    public Spot Spot { get; set; } = null!;
    public DateTime FetchedAt { get; set; } = DateTime.UtcNow;

    // Houle
    public double SwellHeight { get; set; }     // mètres
    public double SwellPeriod { get; set; }     // secondes
    public double SwellDirection { get; set; }  // degrés

    // Vent
    public double WindSpeed { get; set; }       // km/h
    public double WindDirection { get; set; }   // degrés

    // Marée (non fournie par Open-Meteo, réservé pour source future)
    public double TideLevel { get; set; }

    public double Score { get; set; }           // 0 à 3
}
