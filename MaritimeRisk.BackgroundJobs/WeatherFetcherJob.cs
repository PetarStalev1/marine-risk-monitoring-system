using MaritimeRisk.Core.Entities;
using MaritimeRisk.Core.Services;
using MaritimeRisk.Infrastructure.Data;
using MaritimeRisk.Infrastructure.Weather;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace MaritimeRisk.BackgroundJobs;

public class WeatherFetcherJob : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<WeatherFetcherJob> _logger;

    public WeatherFetcherJob(IServiceScopeFactory scopeFactory, ILogger<WeatherFetcherJob> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("WeatherFetcherJob started.");

        // Първо изчакай малко за да се стартира приложението
        await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await FetchWeatherAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in WeatherFetcherJob");
            }

            // Fetch на всеки 10 минути
            await Task.Delay(TimeSpan.FromMinutes(10), stoppingToken);
        }
    }

    private async Task FetchWeatherAsync()
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<MaritimeDbContext>();
        var client = scope.ServiceProvider.GetRequiredService<OpenWeatherMapClient>();

        var zones = await context.Zones
            .Include(z => z.WeatherSnapshot)
            .Where(z => z.IsActive)
            .ToListAsync();

        var profiles = await context.RiskProfiles.ToListAsync();
        var now = DateTime.UtcNow;
        bool shouldLog = true; 

        foreach (var zone in zones)
        {
            var data = await client.GetWeatherAsync(zone.Latitude, zone.Longitude);
            if (data == null)
            {
                _logger.LogWarning("No weather data for zone {Name}", zone.Name);
                continue;
            }

            if (zone.WeatherSnapshot == null)
            {
                context.WeatherSnapshots.Add(new WeatherSnapshot
                {
                    ZoneId = zone.Id,
                    WindSpeedKnots = data.WindSpeedKnots,
                    WaveHeightMeters = data.WaveHeightMeters,
                    VisibilityKm = data.VisibilityKm,
                    CurrentSpeedKnots = data.CurrentSpeedKnots,
                    WeatherCondition = data.Condition,
                    FetchedAt = now
                });
            }
            else
            {
                zone.WeatherSnapshot.WindSpeedKnots = data.WindSpeedKnots;
                zone.WeatherSnapshot.WaveHeightMeters = data.WaveHeightMeters;
                zone.WeatherSnapshot.VisibilityKm = data.VisibilityKm;
                zone.WeatherSnapshot.CurrentSpeedKnots = data.CurrentSpeedKnots;
                zone.WeatherSnapshot.WeatherCondition = data.Condition;
                zone.WeatherSnapshot.FetchedAt = now;
            }

            var risk = RiskCalculator.Calculate(new Core.Entities.WeatherSnapshot
            {
                WindSpeedKnots = data.WindSpeedKnots,
                WaveHeightMeters = data.WaveHeightMeters,
                VisibilityKm = data.VisibilityKm,
                CurrentSpeedKnots = data.CurrentSpeedKnots
            }, profiles);

            context.RiskAssessmentLogs.Add(new RiskAssessmentLog
            {
                ZoneId = zone.Id,
                RiskLevel = risk,
                WindSpeedKnots = data.WindSpeedKnots,
                WaveHeightMeters = data.WaveHeightMeters,
                VisibilityKm = data.VisibilityKm,
                AssessedAt = now
            });

            _logger.LogInformation("Zone {Name}: {Risk} (wind: {Wind:F1} kn)", zone.Name, risk, data.WindSpeedKnots);
        }

        await context.SaveChangesAsync();
        _logger.LogInformation("Weather fetched for {Count} zones.", zones.Count);
    }
}