using Microsoft.EntityFrameworkCore;
using Offshore.Api.Data;

namespace Offshore.Api.Services;

public class ConditionsRefreshService(
    IServiceScopeFactory scopeFactory,
    ILogger<ConditionsRefreshService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Refresh immédiat au démarrage
        await RefreshAllAsync(stoppingToken);

        using var timer = new PeriodicTimer(TimeSpan.FromHours(1));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await RefreshAllAsync(stoppingToken);
        }
    }

    private async Task RefreshAllAsync(CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var conditionsService = scope.ServiceProvider.GetRequiredService<ConditionsService>();

        var spots = await db.Spots.ToListAsync(ct);
        logger.LogInformation("Refresh conditions pour {Count} spot(s)", spots.Count);

        foreach (var spot in spots)
        {
            try
            {
                await conditionsService.RefreshForSpotAsync(spot);
                logger.LogInformation("Spot {SpotId} ({Name}) rafraîchi", spot.Id, spot.Name);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erreur refresh conditions spot {SpotId} ({Name})", spot.Id, spot.Name);
            }

            await Task.Delay(500, ct);
        }
    }
}
