using System.Net.Http;
using System.Text.Json;
using WeatherApp.Models;

namespace WeatherApp.Services;

public class WeatherService {
    private readonly HttpClient _httpClient = new();

    public async Task<WeatherData?> GetTokyoWeatherAsync() {
        string url =
            "https://api.open-meteo.com/v1/forecast" +
            "?latitude=35.6895" +
            "&longitude=139.6917" +
            "&current=temperature_2m,relative_humidity_2m,weather_code,wind_speed_10m" +
            "&daily=weather_code,temperature_2m_max,temperature_2m_min,precipitation_probability_max" +
            "&forecast_days=7" +
            "&timezone=Asia/Tokyo";

        var response = await _httpClient.GetAsync(url);

        response.EnsureSuccessStatusCode();

        string json = await response.Content.ReadAsStringAsync();

        using JsonDocument doc = JsonDocument.Parse(json);

        var current =
            doc.RootElement.GetProperty("current");

        var weatherData = new WeatherData {
            Temperature = current
                .GetProperty("temperature_2m")
                .GetDouble(),

            Humidity = current
                .GetProperty("relative_humidity_2m")
                .GetInt32(),

            WeatherCode = current
                .GetProperty("weather_code")
                .GetInt32(),

            WindSpeed = current
                .GetProperty("wind_speed_10m")
                .GetDouble()
        };

        var daily =
            doc.RootElement.GetProperty("daily");

        var dates =
            daily.GetProperty("time");

        var weatherCodes =
            daily.GetProperty("weather_code");

        var maxTemps =
            daily.GetProperty("temperature_2m_max");

        var minTemps =
            daily.GetProperty("temperature_2m_min");

        var precipitationProbabilities =
            daily.GetProperty("precipitation_probability_max");

        for (int i = 0; i < dates.GetArrayLength(); i++) {
            weatherData.DailyForecasts.Add(
                new DailyForecast {
                    Date = DateTime.Parse(
                        dates[i].GetString()!),

                    WeatherCode = weatherCodes[i].GetInt32(),

                    MaxTemperature = maxTemps[i].GetDouble(),

                    MinTemperature = minTemps[i].GetDouble(),

                    PrecipitationProbability =
                        precipitationProbabilities[i].GetInt32()
                });
        }

        return weatherData;
    }
}