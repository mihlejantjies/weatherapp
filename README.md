# MJ | Weather (WPF)

A Windows desktop weather app built with C# and WPF. It shows the current weather and a 5-day forecast for any city, and its look changes with the time of day.

This is the desktop version of the HTML, CSS and JavaScript weather app.

## Features

- Search for any city in the world
- Current temperature, conditions, feels-like, humidity and wind speed
- 5-day forecast
- Switch between °C and °F
- **My location** button (📍) to get the weather where you are
- Remembers the last city you searched for (Johannesburg the first time)
- Theme that follows the city's local time: morning, midday, afternoon, evening and midnight
- Weather tint on the sky for cloud, rain, snow and storms
- Moon icon and twinkling stars at night
- Floating weather icon and fade-in animations
- Clear messages for a city that isn't found, a lost connection or denied location access

## Requirements

- Windows 10 (version 2004) or Windows 11
- Visual Studio with the **.NET desktop development** workload
- An internet connection (no API key needed)

## Getting Started

1. Open Visual Studio and select **Create a new project**.
2. Choose **WPF Application** (C#, the one that is not ".NET Framework") and name it `WeatherApp`.
3. Copy the project files into the project folder, replacing the ones Visual Studio created.
4. Open `WeatherApp.csproj` and check the `TargetFramework` line. If your Visual Studio uses a different .NET version, change `net8.0` to match, for example `net10.0-windows10.0.19041.0`. Keep the `-windows10.0.19041.0` part, because the location feature needs it.
5. Press **F5** to build and run.

## Usage

| Action | How |
|--------|-----|
| Search for a city | Type a name and press Enter or click 🔍 |
| Use your location | Click 📍 and allow access when Windows asks |
| Change units | Click the **Switch to °F / °C** button |

If the location button says access was denied, open **Windows Settings > Privacy & security > Location** and turn on location services and **Let desktop apps access your location**.

## Time of Day Themes

The theme uses the local time in the city being shown, not the time on your computer.

| Period | Hours | Look |
|--------|-------|------|
| Morning | 05:00–10:59 | Peach and gold sunrise |
| Midday | 11:00–13:59 | Bright blue sky |
| Afternoon | 14:00–16:59 | Warm orange |
| Evening | 17:00–20:59 | Purple and pink dusk with faint stars |
| Midnight | 21:00–04:59 | Dark navy with twinkling stars |

## Project Structure

| File | Purpose |
|------|---------|
| `WeatherApp.csproj` | Project settings and target framework |
| `App.xaml` / `App.xaml.cs` | Application start-up |
| `MainWindow.xaml` | The window layout and styles |
| `MainWindow.xaml.cs` | Button events, theme, stars and location |
| `WeatherService.cs` | Requests to the Open-Meteo weather services |
| `Models.cs` | JSON data classes, weather codes and time-of-day periods |

## How It Works

The app uses two free [Open-Meteo](https://open-meteo.com/) services, which need no API key:

1. **Geocoding API** turns a city name into coordinates.
2. **Forecast API** returns the current weather and daily forecast for those coordinates.

`WeatherService` sends the requests with `HttpClient`, and `System.Text.Json` converts the replies into the classes in `Models.cs`. Coordinates are written with `CultureInfo.InvariantCulture` so the decimal point stays a `.` on computers set to a region that uses a comma.

Main methods in `MainWindow.xaml.cs`:

| Method | Purpose |
|--------|---------|
| `SearchCityAsync` | Finds a city, then loads its weather |
| `LoadWeatherAsync` | Gets the weather and saves the city |
| `Render` | Updates the window with the current weather and forecast |
| `ApplyTheme` | Sets the sky, weather tint and stars |
| `LocateButton_Click` | Gets your position with the Windows location service |

## Customisation

| Change | Where |
|--------|-------|
| Hour ranges for each period | `GetPeriod` in `Models.cs` |
| Sky colours | `ApplyTheme` in `MainWindow.xaml.cs` |
| Weather tint | The `Tint.Background` block in `ApplyTheme` |
| Default city | The `"Johannesburg"` fallback in `LoadLastCity` |
| Window size | `Height` and `Width` at the top of `MainWindow.xaml` |

## Privacy

- Your location is only requested when you click 📍, and it is read once, not tracked.
- Coordinates are sent only to Open-Meteo to get the forecast.
- The only thing saved on your computer is the name of the last city you searched for, in `%LocalAppData%\MJWeather\lastcity.txt`.

## Limitations

- Windows only
- Needs an internet connection
- Shows only the best match when several cities share a name
- Wind speed is always in km/h
- The forecast shows daily highs and lows, with no hourly detail
- Emoji weather icons look best on Windows 10 and 11, and may appear in a single colour on some setups

## Credits

Weather data from [Open-Meteo](https://open-meteo.com/).
