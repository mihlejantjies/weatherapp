using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Windows.Devices.Geolocation;

namespace WeatherApp
{
    public partial class MainWindow : Window
    {
        private readonly WeatherService _service = new();
        private readonly List<(System.Windows.Shapes.Ellipse Dot, double X, double Y)> _stars = new();

        private ForecastResponse? _weather;     // the last weather that was loaded
        private string _placeName = "";
        private bool _useFahrenheit;

        // The last city searched is saved in this file
        private static readonly string SavePath = System.IO.Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "MJWeather", "lastcity.txt");

        public MainWindow()
        {
            InitializeComponent();
            BuildStars();

            // Load the last city (or Johannesburg the first time) when the window opens
            Loaded += async (_, _) => await SearchCityAsync(LoadLastCity(), save: true);
        }

        // ---------- Button and key events ----------

        private async void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            await SearchCityAsync(CityBox.Text.Trim(), save: true);
        }

        private async void CityBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                await SearchCityAsync(CityBox.Text.Trim(), save: true);
        }

        private async void LocateButton_Click(object sender, RoutedEventArgs e)
        {
            ShowMessage("Finding your location...");
            SetBusy(true);

            try
            {
                var access = await Geolocator.RequestAccessAsync();
                if (access != GeolocationAccessStatus.Allowed)
                {
                    ShowMessage("Location access was denied. Turn on location for desktop apps in " +
                                "Windows settings, or search for a city instead.");
                    return;
                }

                var locator = new Geolocator { DesiredAccuracyInMeters = 1000 };
                var position = await locator.GetGeopositionAsync(
                    TimeSpan.FromMinutes(10), TimeSpan.FromSeconds(10));

                var point = position.Coordinate.Point.Position;
                await LoadWeatherAsync(point.Latitude, point.Longitude, "Your location", save: false);
            }
            catch (Exception)
            {
                ShowMessage("Could not get your location. Try searching for a city instead.");
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void UnitButton_Click(object sender, RoutedEventArgs e)
        {
            _useFahrenheit = !_useFahrenheit;
            if (_weather != null) Render();
        }

        // ---------- Loading data ----------

        private async Task SearchCityAsync(string name, bool save)
        {
            if (string.IsNullOrWhiteSpace(name)) return;

            ShowMessage("Loading...");
            SetBusy(true);

            try
            {
                var place = await _service.FindCityAsync(name);
                if (place == null)
                {
                    ShowMessage("City not found. Check the spelling and try again.");
                    return;
                }

                string label = string.IsNullOrEmpty(place.Country)
                    ? place.Name
                    : $"{place.Name}, {place.Country}";

                await LoadWeatherAsync(place.Latitude, place.Longitude, label, save, place.Name);
            }
            catch (Exception)
            {
                ShowMessage("Could not load weather. Check your internet connection.");
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async Task LoadWeatherAsync(double lat, double lon, string label,
                                            bool save, string? cityToSave = null)
        {
            try
            {
                _weather = await _service.GetForecastAsync(lat, lon);
                _placeName = label;

                if (save && cityToSave != null) SaveLastCity(cityToSave);

                ShowMessage("");
                Render();
            }
            catch (Exception)
            {
                ShowMessage("Could not load weather. Check your internet connection.");
            }
        }

        // ---------- Showing the data ----------

        private void Render()
        {
            if (_weather == null) return;

            var now = _weather.Current;
            var look = WeatherInfo.Describe(now.WeatherCode);
            string icon = look.Icon;

            // The hour in the city being shown, not on this computer
            var cityTime = DateTime.Parse(now.Time, CultureInfo.InvariantCulture);
            var period = WeatherInfo.GetPeriod(cityTime.Hour);

            // Show a moon instead of the sun after dark
            bool isNight = cityTime.Hour >= 19 || cityTime.Hour < 5;
            if (isNight && now.WeatherCode <= 1) icon = "🌙";
            if (isNight && now.WeatherCode == 2) icon = "☁️";

            ApplyTheme(period.Name, look.Theme);

            CityText.Text = _placeName;
            PeriodText.Text = $"{period.Icon} {period.Greeting} · {cityTime:HH:mm}";
            IconText.Text = icon;
            TempText.Text = FormatTemp(now.Temperature);
            DescText.Text = look.Description;
            FeelsText.Text = FormatTemp(now.FeelsLike);
            HumidityText.Text = $"{Math.Round(now.Humidity)}%";
            WindText.Text = $"{Math.Round(now.WindSpeed)} km/h";
            UnitButton.Content = _useFahrenheit ? "Switch to °C" : "Switch to °F";

            // Next 5 days (index 0 is today, so start at 1)
            var daily = _weather.Daily;
            var days = new List<ForecastDay>();
            var culture = new CultureInfo("en-ZA");

            for (int i = 1; i <= 5 && i < daily.Time.Count; i++)
            {
                var date = DateTime.ParseExact(daily.Time[i], "yyyy-MM-dd", CultureInfo.InvariantCulture);
                days.Add(new ForecastDay(
                    date.ToString("ddd", culture),
                    WeatherInfo.Describe(daily.WeatherCode[i]).Icon,
                    FormatTemp(daily.High[i]),
                    FormatTemp(daily.Low[i])));
            }
            ForecastList.ItemsSource = days;

            // Fade the weather in
            CurrentPanel.Visibility = Visibility.Visible;
            CurrentPanel.BeginAnimation(OpacityProperty,
                new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(500)));
        }

        private string FormatTemp(double celsius)
        {
            double value = _useFahrenheit ? celsius * 9 / 5 + 32 : celsius;
            return Math.Round(value, MidpointRounding.AwayFromZero) + "°";
        }

        private void ShowMessage(string text) => MessageText.Text = text;

        private void SetBusy(bool busy)
        {
            SearchButton.IsEnabled = !busy;
            LocateButton.IsEnabled = !busy;
        }

        // ---------- Time of day theme ----------

        private void ApplyTheme(string period, string weather)
        {
            // Sky colour for the time of day
            Root.Background = period switch
            {
                "morning"   => Sky("#FFB88C", "#FFD86F", "#7FC8F8"),
                "midday"    => Sky("#1E90FF", "#5EC8FF", "#BFEAFF"),
                "afternoon" => Sky("#F6A623", "#F76B1C", "#E8505B"),
                "evening"   => Sky("#3B2F7A", "#B24A8A", "#FF8A5C"),
                _           => Sky("#060818", "#121A3F", "#231A4A")   // midnight
            };

            // Weather darkens or tints the sky
            Tint.Background = weather switch
            {
                "cloudy" => new SolidColorBrush(Color.FromArgb(115, 70, 80, 95)),
                "rainy"  => new SolidColorBrush(Color.FromArgb(140, 30, 50, 80)),
                "snowy"  => new SolidColorBrush(Color.FromArgb(89, 200, 220, 240)),
                "stormy" => new SolidColorBrush(Color.FromArgb(166, 20, 10, 40)),
                _        => Brushes.Transparent
            };

            // Stars at night
            bool night = period == "midnight";
            bool dusk = period == "evening";
            StarCanvas.Visibility = (night || dusk) ? Visibility.Visible : Visibility.Collapsed;
            StarCanvas.Opacity = dusk ? 0.4 : 1.0;
        }

        private static Brush Sky(string top, string middle, string bottom)
        {
            return new LinearGradientBrush(
                new GradientStopCollection
                {
                    new GradientStop((Color)ColorConverter.ConvertFromString(top), 0.0),
                    new GradientStop((Color)ColorConverter.ConvertFromString(middle), 0.6),
                    new GradientStop((Color)ColorConverter.ConvertFromString(bottom), 1.0)
                },
                new Point(0, 0), new Point(0.4, 1));
        }

        // ---------- Twinkling stars ----------

        private void BuildStars()
        {
            var random = new Random(7);

            for (int i = 0; i < 45; i++)
            {
                double size = random.Next(2, 4);
                var dot = new System.Windows.Shapes.Ellipse
                {
                    Width = size,
                    Height = size,
                    Fill = Brushes.White
                };

                dot.BeginAnimation(OpacityProperty, new DoubleAnimation(1, 0.3,
                    TimeSpan.FromSeconds(1.5 + random.NextDouble() * 2.5))
                {
                    AutoReverse = true,
                    RepeatBehavior = RepeatBehavior.Forever,
                    BeginTime = TimeSpan.FromSeconds(random.NextDouble() * 2)
                });

                StarCanvas.Children.Add(dot);
                _stars.Add((dot, random.NextDouble(), random.NextDouble()));
            }
        }

        // Spread the stars across the window whenever its size changes
        private void StarCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            foreach (var (dot, x, y) in _stars)
            {
                Canvas.SetLeft(dot, x * StarCanvas.ActualWidth);
                Canvas.SetTop(dot, y * StarCanvas.ActualHeight);
            }
        }

        // ---------- Remembering the last city ----------

        private static string LoadLastCity()
        {
            try
            {
                if (File.Exists(SavePath))
                {
                    string city = File.ReadAllText(SavePath).Trim();
                    if (city.Length > 0) return city;
                }
            }
            catch (Exception) { }

            return "Johannesburg";
        }

        private static void SaveLastCity(string city)
        {
            try
            {
                Directory.CreateDirectory(System.IO.Path.GetDirectoryName(SavePath)!);
                File.WriteAllText(SavePath, city);
            }
            catch (Exception) { }
        }
    }
}
