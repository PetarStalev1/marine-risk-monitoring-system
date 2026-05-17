using MaritimeRisk.Core.Enums;

namespace MaritimeRisk.Core.Entities;

public class Zone
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public double RadiusNm { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public WeatherSnapshot? WeatherSnapshot { get; set; }
    public ICollection<RiskAssessmentLog> RiskLogs { get; set; } = new List<RiskAssessmentLog>();
}