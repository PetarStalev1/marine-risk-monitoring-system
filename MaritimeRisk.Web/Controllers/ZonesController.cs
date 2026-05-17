using MaritimeRisk.Core.Services;
using MaritimeRisk.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MaritimeRisk.Web.Controllers;

public class ZonesController : Controller
{
    private readonly MaritimeDbContext _context;

    public ZonesController(MaritimeDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet("/api/zones")]
    public async Task<IActionResult> GetZones()
    {
        var profiles = await _context.RiskProfiles.ToListAsync();

        var zones = await _context.Zones
            .Include(z => z.WeatherSnapshot)
            .Where(z => z.IsActive)
            .ToListAsync();

        var result = zones.Select(z =>
        {
            var risk = z.WeatherSnapshot != null
                ? RiskCalculator.Calculate(z.WeatherSnapshot, profiles)
                : Core.Enums.RiskLevel.Low;

            return new
            {
                id = z.Id,
                name = z.Name,
                description = z.Description,
                latitude = z.Latitude,
                longitude = z.Longitude,
                radiusNm = z.RadiusNm,
                riskLevel = (int)risk,
                riskLabel = RiskCalculator.GetRiskLabel(risk),
                riskColor = RiskCalculator.GetRiskColor(risk),
                weather = z.WeatherSnapshot == null ? null : new
                {
                    windSpeedKnots = z.WeatherSnapshot.WindSpeedKnots,
                    waveHeightMeters = z.WeatherSnapshot.WaveHeightMeters,
                    visibilityKm = z.WeatherSnapshot.VisibilityKm,
                    currentSpeedKnots = z.WeatherSnapshot.CurrentSpeedKnots,
                    condition = z.WeatherSnapshot.WeatherCondition,
                    fetchedAt = z.WeatherSnapshot.FetchedAt
                }
            };
        });

        return Ok(result);
    }

    [HttpGet("/api/zones/{id}/logs")]
    public async Task<IActionResult> GetZoneLogs(int id)
    {
        var logs = await _context.RiskAssessmentLogs
            .Where(l => l.ZoneId == id)
            .OrderByDescending(l => l.AssessedAt)
            .Take(20)
            .Select(l => new
            {
                riskLevel = (int)l.RiskLevel,
                riskLabel = RiskCalculator.GetRiskLabel(l.RiskLevel),
                riskColor = RiskCalculator.GetRiskColor(l.RiskLevel),
                windSpeedKnots = l.WindSpeedKnots,
                waveHeightMeters = l.WaveHeightMeters,
                visibilityKm = l.VisibilityKm,
                assessedAt = l.AssessedAt
            })
            .ToListAsync();

        return Ok(logs);
    }
}