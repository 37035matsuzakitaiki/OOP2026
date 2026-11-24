namespace WeatherApp.Models;

public class WeatherData {
    // 現在の天気

    public double Temperature { get; set; }

    public int WeatherCode { get; set; }

    public int Humidity { get; set; }

    public double WindSpeed { get; set; }

    // 7日間予報

    public List<DailyForecast> DailyForecasts { get; set; }
        = new();
}