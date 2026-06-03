using System.Text.Json.Serialization;

namespace ITEC634WeatherApp.Models;

public class OpenWeatherResponse
{
    [JsonPropertyName("main")]
    public MainInfo Main { get; set; } = new MainInfo();

    [JsonPropertyName("weather")]
    public WeatherInfo[]? Weather { get; set; }
}

public class MainInfo
{
    [JsonPropertyName("temp")]
    public double Temp { get; set; }
}

public class WeatherInfo
{
    [JsonPropertyName("main")]
    public string? Main { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }
}
