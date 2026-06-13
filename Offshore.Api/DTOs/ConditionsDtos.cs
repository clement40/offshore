namespace Offshore.Api.DTOs;

public record ConditionsResponse(
    int SpotId,
    DateTime FetchedAt,
    double SwellHeight,
    double SwellPeriod,
    double SwellDirection,
    double WindSpeed,
    double WindDirection,
    double TideLevel,
    double Score,
    ScoreDetailsDto ScoreDetails
);

public record ScoreDetailsDto(
    double SwellScore,      // qualité houle 0..1
    double PeriodScore,     // qualité période 0..1
    double WindScore,       // facteur vent 0..1
    bool IsOffshore,
    string WindOrientation, // "Offshore" | "SideShore" | "Onshore"
    double FinalScore       // score final 0..3
);

public record ForecastSlot(int Hour, double SwellHeight, double SwellPeriod, double WindSpeed, double WindDirection, double Score);

public record DayForecast(string Date, int MaxScore, List<ForecastSlot> Slots);
