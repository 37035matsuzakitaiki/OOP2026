using WeatherApp.Models;
using System;
using System.Threading.Tasks;
using System.Windows;
using WeatherApp.Services;

namespace WeatherApp {
    public partial class MainWindow : Window {
        private readonly WeatherService _weatherService;

        public MainWindow() {
            InitializeComponent();

            _weatherService = new WeatherService();

            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(
           object sender,
           RoutedEventArgs e) 
            {
            await LoadWeatherAsync();
            }
        private async Task LoadWeatherAsync() {
            try {
                var weather = await _weatherService.GetTokyoWeatherAsync();

                if (weather == null) {
                    MessageBox.Show("天気情報を取得できませんでした。");
                    return;
                }

                // 現在の天気

                WeatherText.Text =
                    $"{GetWeatherIcon(weather.WeatherCode)} " +
                    $"{GetWeatherDescription(weather.WeatherCode)}";

                TemperatureText.Text =
                    $"気温：{weather.Temperature:F1} ℃";

                HumidityText.Text =
                    $"湿度：{weather.Humidity}%";

                WindSpeedText.Text =
                    $"風速：{weather.WindSpeed:F1} km/h";

                // 7日間予報

                var forecastItems = weather.DailyForecasts
                    .Select(f => new ForecastDisplayModel {
                        Date = f.Date.ToString("MM/dd(ddd)"),

                        Weather =
                            $"{GetWeatherIcon(f.WeatherCode)} " +
                            $"{GetWeatherDescription(f.WeatherCode)}",

                        TemperatureRange =
                            $"最高 {f.MaxTemperature:F1}℃ / 最低 {f.MinTemperature:F1}℃",

                        RainProbability =
                            $"降水確率：{f.PrecipitationProbability}%"
                    })
                    .ToList();

                ForecastListBox.ItemsSource = forecastItems;
            }
            catch (Exception ex) {
                MessageBox.Show(
                    ex.Message,
                    "エラー",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        

        private string GetWeatherDescription(int weatherCode) {
            return weatherCode switch {
                0 => "快晴",
                1 => "晴れ",
                2 => "一部曇り",
                3 => "曇り",

                45 => "霧",
                48 => "霧",

                >= 51 and <= 67 => "雨",

                >= 71 and <= 77 => "雪",

                >= 80 and <= 82 => "にわか雨",

                95 => "雷雨",

                _ => $"コード:{weatherCode}"
            };
        }

        private string GetWeatherIcon(int weatherCode) {
            return weatherCode switch {
                0 => "☀️",
                1 => "🌤️",
                2 => "⛅",
                3 => "☁️",

                45 => "🌫️",
                48 => "🌫️",

                >= 51 and <= 67 => "🌧️",

                >= 71 and <= 77 => "❄️",

                >= 80 and <= 82 => "🌦️",

                95 => "⛈️",

                _ => "❓"
            };
        }
    }
}