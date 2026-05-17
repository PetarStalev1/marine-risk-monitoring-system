using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace MaritimeRisk.Infrastructure.Weather;

public class OpenWeatherMapClient
{
    private readonly HttpClient _http;
    private readonly string _apiKey;
    private readonly string _baseUrl;

    public OpenWeatherMapClient(HttpClient http, IConfiguration config)
    {
        _http = http;
        _apiKey = config["WeatherApi:ApiKey"]!;
        _baseUrl = config["WeatherApi:BaseUrl"]!;
    }

    public async Task<WeatherData?> GetWeatherAsync(double lat, double lon)
    {
        try
        {
            var weatherUrl = $"{_baseUrl}/weather?lat={lat}&lon={lon}&appid={_apiKey}&units=metric";
            var weatherRes = await _http.GetAsync(weatherUrl);
            if (!weatherRes.IsSuccessStatusCode) return null;

            var weatherJson = await weatherRes.Content.ReadAsStringAsync();
            var weather = JsonDocument.Parse(weatherJson).RootElement;

            var oneCallUrl = $"https://api.openweathermap.org/data/3.0/onecall?lat={lat}&lon={lon}&appid={_apiKey}&units=metric&exclude=minutely,hourly,daily,alerts";
            double waveHeight = 0;

            try
            {
                var oneCallRes = await _http.GetAsync(oneCallUrl);
                if (oneCallRes.IsSuccessStatusCode)
                {
                    var oneCallJson = await oneCallRes.Content.ReadAsStringAsync();
                    var oneCall = JsonDocument.Parse(oneCallJson).RootElement;
                    if (oneCall.TryGetProperty("current", out var current) &&
                        current.TryGetProperty("wave_height", out var wh))
                    {
                        waveHeight = wh.GetDouble();
                    }
                }
            }
            catch { }

            var windMps = weather.GetProperty("wind").GetProperty("speed").GetDouble();
            var windKnots = windMps * 1.944;

            var visibilityM = weather.TryGetProperty("visibility", out var vis) ? vis.GetDouble() : 10000;
            var visibilityKm = visibilityM / 1000.0;

            if (waveHeight == 0)
                waveHeight = Math.Min(windKnots * 0.1, 8);

            var condition = weather.GetProperty("weather")[0].GetProperty("main").GetString() ?? "Clear";

            return new WeatherData
            {
                WindSpeedKnots = windKnots,
                WaveHeightMeters = waveHeight,
                VisibilityKm = visibilityKm,
                CurrentSpeedKnots = windKnots * 0.05, 
                Condition = condition
            };
        }
        catch
        {
            return null;
        }
    }
}

public class WeatherData
{
    public double WindSpeedKnots { get; set; }
    public double WaveHeightMeters { get; set; }
    public double VisibilityKm { get; set; }
    public double CurrentSpeedKnots { get; set; }
    public string Condition { get; set; } = string.Empty;
}