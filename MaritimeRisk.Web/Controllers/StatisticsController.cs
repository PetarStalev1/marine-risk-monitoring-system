using MaritimeRisk.Core.Enums;
using MaritimeRisk.Core.Services;
using MaritimeRisk.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MaritimeRisk.Web.Controllers;

public class StatisticsController : Controller
{
    private readonly MaritimeDbContext _context;

    public StatisticsController(MaritimeDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet("/api/statistics/summary")]
    public async Task<IActionResult> GetSummary()
    {
        var zones = await _context.Zones
            .Include(z => z.WeatherSnapshot)
            .Where(z => z.IsActive)
            .ToListAsync();

        var profiles = await _context.RiskProfiles.ToListAsync();

        var zoneStats = zones.Select(z =>
        {
            var risk = z.WeatherSnapshot != null
                ? Core.Services.RiskCalculator.Calculate(z.WeatherSnapshot, profiles)
                : RiskLevel.Low;

            return new
            {
                name = z.Name,
                riskLevel = (int)risk,
                riskLabel = RiskCalculator.GetRiskLabel(risk),
                riskColor = RiskCalculator.GetRiskColor(risk),
                wind = z.WeatherSnapshot?.WindSpeedKnots ?? 0,
                wave = z.WeatherSnapshot?.WaveHeightMeters ?? 0,
                visibility = z.WeatherSnapshot?.VisibilityKm ?? 0,
            };
        }).ToList();

        var counts = new
        {
            low = zoneStats.Count(z => z.riskLevel == 1),
            moderate = zoneStats.Count(z => z.riskLevel == 2),
            high = zoneStats.Count(z => z.riskLevel == 3),
            critical = zoneStats.Count(z => z.riskLevel == 4),
        };

        return Ok(new { zones = zoneStats, counts });
    }
}