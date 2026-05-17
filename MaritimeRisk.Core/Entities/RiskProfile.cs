using MaritimeRisk.Core.Enums;

namespace MaritimeRisk.Core.Entities;

public class RiskProfile
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public double MaxWindSpeedKnots { get; set; }
    public double MaxWaveHeightMeters { get; set; }
    public double MinVisibilityKm { get; set; }
    public double MaxCurrentSpeedKnots { get; set; }

    public RiskLevel RiskLevel { get; set; }
    public int Priority { get; set; }
}