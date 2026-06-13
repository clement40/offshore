using Microsoft.AspNetCore.Mvc;
using Offshore.Api.DTOs;
using Offshore.Api.Services;

namespace Offshore.Api.Controllers;

[ApiController]
[Route("api/v1/conditions")]
public class ConditionsController(ConditionsService conditionsService) : ControllerBase
{
    [HttpGet("{spotId}")]
    public async Task<IActionResult> GetBySpot(int spotId)
    {
        var result = await conditionsService.GetConditionsWithDetailsAsync(spotId);
        if (result is null) return NotFound();

        var (conditions, details) = result.Value;

        return Ok(new ConditionsResponse(
            SpotId: conditions.SpotId,
            FetchedAt: conditions.FetchedAt,
            SwellHeight: conditions.SwellHeight,
            SwellPeriod: conditions.SwellPeriod,
            SwellDirection: conditions.SwellDirection,
            WindSpeed: conditions.WindSpeed,
            WindDirection: conditions.WindDirection,
            TideLevel: conditions.TideLevel,
            Score: details.FinalScore, // toujours frais (recalculé), évite la note en cache pendant 1h
            ScoreDetails: new ScoreDetailsDto(
                SwellScore: details.SwellScore,
                PeriodScore: details.PeriodScore,
                WindScore: details.WindScore,
                IsOffshore: details.IsOffshore,
                WindOrientation: details.WindOrientation.ToString(),
                FinalScore: details.FinalScore
            )
        ));
    }

    [HttpGet("{spotId}/forecast")]
    public async Task<IActionResult> GetForecast(int spotId)
    {
        var forecast = await conditionsService.GetForecastAsync(spotId);
        if (forecast is null) return NotFound();
        return Ok(forecast);
    }

    [HttpGet("{spotId}/multiday")]
    public async Task<IActionResult> GetMultiDay(int spotId)
    {
        var result = await conditionsService.GetMultiDayForecastAsync(spotId);
        if (result is null) return NotFound();
        return Ok(result);
    }
}
