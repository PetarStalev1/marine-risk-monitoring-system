using MaritimeRisk.Core.Entities;
using MaritimeRisk.Core.Services;
using MaritimeRisk.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace MaritimeRisk.BackgroundJobs;

public class WeatherSimulatorJob : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<WeatherSimulatorJob> _logger;
    private readonly Random _rng = new();

    private readonly Dictionary<int, (double wind, double wave, double vis, double current)> _baselines = new();

    public WeatherSimulatorJob(IServiceScopeFactory scopeFactory, ILogger<WeatherSimulatorJob> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("WeatherSimulatorJob started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await SimulateWeatherAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in WeatherSimulatorJob");
            }

            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }

    private async Task SimulateWeatherAsync()
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<MaritimeDbContext>();

        var zones = await context.Zones
            .Include(z => z.WeatherSnapshot)
            .Where(z => z.IsActive)
            .ToListAsync();

        var profiles = await context.RiskProfiles.ToListAsync();
        var now = DateTime.UtcNow;
        bool shouldLog = now.Minute % 15 == 0 && now.Second < 35;

        foreach (var zone in zones)
        {
            if (!_baselines.ContainsKey(zone.Id))
            {
                var profile = zone.Id % 4;
                _baselines[zone.Id] = profile switch
                {
                    0 => (wind: 65, wave: 7, vis: 0.3, current: 4.5), 
                    1 => (wind: 45, wave: 5, vis: 0.8, current: 3.5), 
                    2 => (wind: 25, wave: 2.5, vis: 2.0, current: 1.5), 
                    _ => (wind: 8, wave: 0.8, vis: 8.0, current: 0.5)  
                };
            }

            var (bWind, bWave, bVis, bCurrent) = _baselines[zone.Id];

            var wind = Math.Max(0, bWind + (_rng.NextDouble() - 0.5) * 6);
            var wave = Math.Max(0, bWave + (_rng.NextDouble() - 0.5) * 0.8);
            var vis = Math.Clamp(bVis + (_rng.NextDouble() - 0.5) * 2, 0.1, 10);
            var current = Math.Max(0, bCurrent + (_rng.NextDouble() - 0.5) * 0.5);

            _baselines[zone.Id] = (
                wind: Math.Clamp(bWind + (_rng.NextDouble() - 0.48) * 2, 0, 70),
                wave: Math.Clamp(bWave + (_rng.NextDouble() - 0.48) * 0.3, 0, 8),
                vis: Math.Clamp(bVis + (_rng.NextDouble() - 0.5) * 0.5, 0.1, 10),
                current: Math.Clamp(bCurrent + (_rng.NextDouble() - 0.5) * 0.2, 0, 5)
            );

            var condition = wind switch
            {
                > 50 => "storm",
                > 33 => "strong wind",
                > 17 => "moderate wind",
                _ => "clear"
            };

            if (zone.WeatherSnapshot == null)
            {
                context.WeatherSnapshots.Add(new WeatherSnapshot
                {
                    ZoneId = zone.Id,
                    WindSpeedKnots = wind,
                    WaveHeightMeters = wave,
                    VisibilityKm = vis,
                    CurrentSpeedKnots = current,
                    WeatherCondition = condition,
                    FetchedAt = now
                });
            }
            else
            {
                zone.WeatherSnapshot.WindSpeedKnots = wind;
                zone.WeatherSnapshot.WaveHeightMeters = wave;
                zone.WeatherSnapshot.VisibilityKm = vis;
                zone.WeatherSnapshot.CurrentSpeedKnots = current;
                zone.WeatherSnapshot.WeatherCondition = condition;
                zone.WeatherSnapshot.FetchedAt = now;
            }

            if (shouldLog)
            {
                var risk = RiskCalculator.Calculate(
                    zone.WeatherSnapshot ?? new WeatherSnapshot
                    {
                        WindSpeedKnots = wind,
                        WaveHeightMeters = wave,
                        VisibilityKm = vis,
                        CurrentSpeedKnots = current
                    }, profiles);

                context.RiskAssessmentLogs.Add(new RiskAssessmentLog
                {
                    ZoneId = zone.Id,
                    RiskLevel = risk,
                    WindSpeedKnots = wind,
                    WaveHeightMeters = wave,
                    VisibilityKm = vis,
                    AssessedAt = now
                });
            }
        }

        await context.SaveChangesAsync();
        _logger.LogInformation("Weather updated for {Count} zones at {Time}", zones.Count, now);
    }
}