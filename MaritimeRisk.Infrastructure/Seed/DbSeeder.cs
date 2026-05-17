using MaritimeRisk.Core.Entities;
using MaritimeRisk.Core.Enums;
using MaritimeRisk.Infrastructure.Data;

namespace MaritimeRisk.Infrastructure.Seed;

public static class DbSeeder
{
    public static async Task SeedAsync(MaritimeDbContext context)
    {
        if (context.Zones.Any()) return;

        var zones = new List<Zone>
        {
            new() { Name = "Варненски залив",     Latitude = 43.18, Longitude = 27.95, RadiusNm = 10 },
            new() { Name = "Бургаски залив",      Latitude = 42.48, Longitude = 27.72, RadiusNm = 12 },
            new() { Name = "Каварненски нос",     Latitude = 43.43, Longitude = 28.34, RadiusNm = 8  },
            new() { Name = "Калиакрия",           Latitude = 43.35, Longitude = 28.47, RadiusNm = 6  },
            new() { Name = "Шабленска зона",      Latitude = 43.53, Longitude = 28.58, RadiusNm = 10 },
            new() { Name = "Несебърски архипелаг",Latitude = 42.66, Longitude = 27.74, RadiusNm = 7  },
        };

        var profiles = new List<RiskProfile>
        {
            new() { Name = "Critical Storm",   MaxWindSpeedKnots = 999, MaxWaveHeightMeters = 999, MinVisibilityKm = 0,   MaxCurrentSpeedKnots = 999, RiskLevel = RiskLevel.Critical, Priority = 40,},
            new() { Name = "High Wind",        MaxWindSpeedKnots = 63,  MaxWaveHeightMeters = 6,   MinVisibilityKm = 0.5, MaxCurrentSpeedKnots = 4,   RiskLevel = RiskLevel.High,     Priority = 30 },
            new() { Name = "Moderate Caution", MaxWindSpeedKnots = 33,  MaxWaveHeightMeters = 3,   MinVisibilityKm = 1,   MaxCurrentSpeedKnots = 2,   RiskLevel = RiskLevel.Moderate, Priority = 20 },
            new() { Name = "Low Risk",         MaxWindSpeedKnots = 15,  MaxWaveHeightMeters = 1.5, MinVisibilityKm = 5,   MaxCurrentSpeedKnots = 1,   RiskLevel = RiskLevel.Low,      Priority = 10 },
        };

        await context.Zones.AddRangeAsync(zones);
        await context.RiskProfiles.AddRangeAsync(profiles);
        await context.SaveChangesAsync();
    }
}