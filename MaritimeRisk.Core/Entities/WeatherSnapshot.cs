namespace MaritimeRisk.Core.Entities;

public class WeatherSnapshot
{
    public int Id { get; set; }
    public int ZoneId { get; set; }

    public double WindSpeedKnots { get; set; }
    public double WaveHeightMeters { get; set; }
    public double VisibilityKm { get; set; }
    public double CurrentSpeedKnots { get; set; }
    public string WeatherCondition { get; set; } = string.Empty; 

    public DateTime FetchedAt { get; set; } = DateTime.UtcNow;

    public Zone Zone { get; set; } = null!;
}