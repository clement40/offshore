namespace Offshore.Api.DTOs;

public record SessionRequest(
    int SpotId,
    DateOnly SessionDate,
    TimeOnly? StartTime,
    TimeOnly? EndTime,
    double RealScore,
    string? Comment
);

public record SessionResponse(
    int Id,
    int SpotId,
    string SpotName,
    DateOnly SessionDate,
    TimeOnly? StartTime,
    TimeOnly? EndTime,
    double PredictedScore,
    double RealScore,
    string? Comment,
    ConditionsSnapshotDto Conditions
);

public record UpdateSessionRequest(
    DateOnly SessionDate,
    TimeOnly? StartTime,
    TimeOnly? EndTime,
    double RealScore,
    string? Comment
);

public record ConditionsSnapshotDto(
    double SwellHeight,
    double SwellPeriod,
    double WindSpeed,
    double Score
);
