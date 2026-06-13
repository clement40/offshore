namespace Offshore.Api.DTOs;

public record SpotRequest(
    string Name,
    double Latitude,
    double Longitude,
    string BreakType,
    string[] IdealOrientations
);

public record SpotResponse(
    int Id,
    string Name,
    string City,
    double Latitude,
    double Longitude,
    string BreakType,
    string[] IdealOrientations
);
