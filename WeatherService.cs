using System.Globalization;
using System.Net.Http.Json;

namespace WeatherApp
{
    public class WeatherService
    {
        private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(10) };

        // Turns a city name into coordinates. Returns null if nothing is found.
        public async Task<GeoResult?> FindCityAsync(string name)
        {
            string url = "https://geocoding-api.open-meteo.com/v1/search" +
                         $"?name={Uri.EscapeDataString(name)}&count=1";

            var response = await Http.GetFromJsonAsync<GeoResponse>(url);
            return response?.Results?.FirstOrDefault();
        }

        public async Task<ForecastResponse> GetForecastAsync(double latitude, double longitude)
        {
            // InvariantCulture keeps the decimal point as "." even on computers
            // set to a region that uses a comma (such as South Africa).
            string lat = latitude.ToString(CultureInfo.InvariantCulture);
            string lon = longitude.ToString(CultureInfo.InvariantCulture);

            string url = "https://api.open-meteo.com/v1/forecast" +
                         $"?latitude={lat}&longitude={lon}" +
                         "&current=temperature_2m,relative_humidity_2m,apparent_temperature,weather_code,wind_speed_10m" +
                         "&daily=weather_code,temperature_2m_max,temperature_2m_min&timezone=auto";

            var forecast = await Http.GetFromJsonAsync<ForecastResponse>(url);
            return forecast ?? throw new InvalidOperationException("Empty response");
        }
    }
}
