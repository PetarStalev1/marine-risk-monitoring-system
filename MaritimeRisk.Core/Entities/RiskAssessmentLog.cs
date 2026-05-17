using MaritimeRisk.Core.Enums;

namespace MaritimeRisk.Core.Entities;

public class RiskAssessmentLog
{
    public int Id { get; set; }
    public int ZoneId { get; set; }

    public RiskLevel RiskLevel { get; set; }

    public double WindSpeedKnots { get; set; }
    public double WaveHeightMeters { get; set; }
    public double VisibilityKm { get; set; }

    public DateTime AssessedAt { get; set; } = DateTime.UtcNow;

    public Zone Zone { get; set; } = null!;
}