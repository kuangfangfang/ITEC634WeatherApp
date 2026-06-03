using System.Net.Http;
using System.Text.Json;
using ITEC634WeatherApp.Models;

namespace ITEC634WeatherApp.Services;

public class WeatherService
{
    private readonly HttpClient _http;

    public WeatherService(HttpClient http)
    {
        _http = http;
    }

    public async Task<OpenWeatherResponse?> GetWeatherAsync(string city, string apiKey)
    {
        if (string.IsNullOrWhiteSpace(city)) return null;
        if (string.IsNullOrWhiteSpace(apiKey)) throw new InvalidOperationException("API key not set.");

        var url = $"https://api.openweathermap.org/data/2.5/weather?q={Uri.EscapeDataString(city)}&units=metric&appid={apiKey}";

        using var resp = await _http.GetAsync(url);
        if (!resp.IsSuccessStatusCode) return null;

        await using var stream = await resp.Content.ReadAsStreamAsync();
        var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var data = await JsonSerializer.DeserializeAsync<OpenWeatherResponse>(stream, opts);
        return data;
    }
}
