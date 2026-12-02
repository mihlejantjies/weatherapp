using System.Text.Json.Serialization;

namespace WeatherApp
{
    // ----- Shapes of the JSON returned by Open-Meteo -----

    public class GeoResponse
    {
        [JsonPropertyName("results")] public List<GeoResult>? Results { get; set; }
    }

    public class GeoResult
    {
        [JsonPropertyName("name")] public string Name { get; set; } = "";
        [JsonPropertyName("country")] public string? Country { get; set; }
        [JsonPropertyName("latitude")] public double Latitude { get; set; }
        [JsonPropertyName("longitude")] public double Longitude { get; set; }
    }

    public class ForecastResponse
    {
        [JsonPropertyName("current")] public CurrentData Current { get; set; } = new();
        [JsonPropertyName("daily")] public DailyData Daily { get; set; } = new();
    }

    public class CurrentData
    {
        [JsonPropertyName("time")] public string Time { get; set; } = "";
        [JsonPropertyName("temperature_2m")] public double Temperature { get; set; }
        [JsonPropertyName("relative_humidity_2m")] public double Humidity { get; set; }
        [JsonPropertyName("apparent_temperature")] public double FeelsLike { get; set; }
        [JsonPropertyName("weather_code")] public int WeatherCode { get; set; }
        [JsonPropertyName("wind_speed_10m")] public double WindSpeed { get; set; }
    }

    public class DailyData
    {
        [JsonPropertyName("time")] public List<string> Time { get; set; } = new();
        [JsonPropertyName("weather_code")] public List<int> WeatherCode { get; set; } = new();
        [JsonPropertyName("temperature_2m_max")] public List<double> High { get; set; } = new();
        [JsonPropertyName("temperature_2m_min")] public List<double> Low { get; set; } = new();
    }

    // One card in the 5-day forecast (the XAML binds to these properties)
    public record ForecastDay(string Day, string Icon, string High, string Low);

    // ----- Helpers for weather codes and time of day -----

    public record WeatherLook(string Icon, string Description, string Theme);
    public record DayPeriod(string Name, string Icon, string Greeting);

    public static class WeatherInfo
    {
        // Weather codes from Open-Meteo
        public static WeatherLook Describe(int code)
        {
            if (code == 0) return new("☀️", "Clear sky", "sunny");
            if (code <= 2) return new("🌤️", "Partly cloudy", "sunny");
            if (code == 3) return new("☁️", "Overcast", "cloudy");
            if (code <= 48) return new("🌫️", "Foggy", "cloudy");
            if (code <= 57) return new("🌦️", "Drizzle", "rainy");
            if (code <= 67) return new("🌧️", "Rain", "rainy");
            if (code <= 77) return new("❄️", "Snow", "snowy");
            if (code <= 82) return new("🌧️", "Rain showers", "rainy");
            if (code <= 86) return new("🌨️", "Snow showers", "snowy");
            return new("⛈️", "Thunderstorm", "stormy");
        }

        public static DayPeriod GetPeriod(int hour)
        {
            if (hour >= 5 && hour < 11) return new("morning", "🌅", "Good morning");
            if (hour >= 11 && hour < 14) return new("midday", "☀️", "Good midday");
            if (hour >= 14 && hour < 17) return new("afternoon", "🌇", "Good afternoon");
            if (hour >= 17 && hour < 21) return new("evening", "🌆", "Good evening");
            return new("midnight", "🌙", "Late night");
        }
    }
}
