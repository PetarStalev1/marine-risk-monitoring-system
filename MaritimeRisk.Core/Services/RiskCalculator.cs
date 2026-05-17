using MaritimeRisk.Core.Entities;
using MaritimeRisk.Core.Enums;

namespace MaritimeRisk.Core.Services;

public static class RiskCalculator
{
    public static RiskLevel Calculate(WeatherSnapshot snapshot, IEnumerable<RiskProfile> profiles)
    {
        var sorted = profiles.OrderByDescending(p => p.Priority);

        foreach (var profile in sorted)
        {
            if (snapshot.WindSpeedKnots >= profile.MaxWindSpeedKnots ||
                snapshot.WaveHeightMeters >= profile.MaxWaveHeightMeters ||
                snapshot.VisibilityKm <= profile.MinVisibilityKm ||
                snapshot.CurrentSpeedKnots >= profile.MaxCurrentSpeedKnots)
            {
                return profile.RiskLevel;
            }
        }

        return RiskLevel.Low;
    }

    public static string GetRiskColor(RiskLevel level) => level switch
    {
        RiskLevel.Low => "#2ecc71",
        RiskLevel.Moderate => "#f39c12",
        RiskLevel.High => "#e67e22",
        RiskLevel.Critical => "#e74c3c",
        _ => "#95a5a6"
    };

    public static string GetRiskLabel(RiskLevel level) => level switch
    {
        RiskLevel.Low => "Нисък риск",
        RiskLevel.Moderate => "Умерен риск",
        RiskLevel.High => "Висок риск",
        RiskLevel.Critical => "Критичен риск",
        _ => "Неизвестен"
    };
}