using Module05;
using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherMovies
{
    internal static class WeatherService
    {
        private const string OpenWeather = "https://api.openweathermap.org";
        private const string KeyError = "OpenWeatherMap не принял ключ API.";

        public static async Task<string> GetAsync(string city, string key, bool week)
        {
            string apiKey = Uri.EscapeDataString(key);
            string geoUrl = OpenWeather + "/geo/1.0/direct?limit=1&q=" + Uri.EscapeDataString(city) + "&appid=" + apiKey;
            var cities = await WebApi.GetJsonAsync<City[]>(geoUrl, KeyError);
            if (cities.Length == 0) return "Город не найден.";

            City place = cities[0];
            string parameters = "lat=" + place.lat.ToString(CultureInfo.InvariantCulture)
                + "&lon=" + place.lon.ToString(CultureInfo.InvariantCulture)
                + "&units=metric&lang=ru&appid=" + apiKey;

            string heading = place.name + ", " + place.country + Environment.NewLine + Environment.NewLine;
            if (!week)
            {
                var current = await WebApi.GetJsonAsync<CurrentWeather>(OpenWeather + "/data/2.5/weather?" + parameters, KeyError);
                return heading + FormatCurrent(LocalDate(current.dt, current.timezone), current.main.temp,
                    current.main.feels_like, current.main.humidity, current.wind.speed, current.weather);
            }

            var forecast = await WebApi.GetJsonAsync<WeekForecast>(
                OpenWeather + "/data/3.0/onecall?exclude=minutely,hourly,alerts&" + parameters,
                "Для прогноза нужен ключ с доступом к OpenWeather One Call API 3.0.");
            return heading + FormatForecast(forecast);
        }

        internal static string FormatForecast(WeekForecast forecast)
        {
            DateTimeOffset today = LocalDate(forecast.current.dt, forecast.timezone_offset);
            var output = new StringBuilder(FormatCurrent(today, forecast.current.temp, forecast.current.feels_like,
                forecast.current.humidity, forecast.current.wind_speed, forecast.current.weather));
            output.AppendLine().AppendLine().AppendLine("Прогноз на ближайшие 7 дней");

            foreach (DailyWeather day in forecast.daily.Where(day => LocalDate(day.dt, forecast.timezone_offset).Date > today.Date).Take(7))
            {
                var date = LocalDate(day.dt, forecast.timezone_offset);
                output.AppendLine($"{date:ddd dd.MM}   {day.temp.min:0.#}…{day.temp.max:0.#} °C, {Description(day.weather)}");
            }
            return output.ToString();
        }

        private static string FormatCurrent(DateTimeOffset date, double temperature, double feels, int humidity,
            double wind, Condition[] conditions)
        {
            return $"Сегодня, {date:dd.MM.yyyy HH:mm}: {Description(conditions)}" + Environment.NewLine
                + $"Температура: {temperature:0.#} °C, ощущается как {feels:0.#} °C" + Environment.NewLine
                + $"Влажность: {humidity} %, ветер: {wind:0.#} м/с";
        }

        private static DateTimeOffset LocalDate(long utc, int offset)
        {
            return DateTimeOffset.FromUnixTimeSeconds(utc).ToOffset(TimeSpan.FromSeconds(offset / 60 * 60));
        }

        private static string Description(Condition[] conditions)
        {
            return conditions?.FirstOrDefault()?.description ?? "нет описания";
        }

        private sealed class City
        {
            public string name { get; set; }
            public string country { get; set; }
            public double lat { get; set; }
            public double lon { get; set; }
        }

        private sealed class CurrentWeather
        {
            public long dt { get; set; }
            public int timezone { get; set; }
            public Temperature main { get; set; }
            public Wind wind { get; set; }
            public Condition[] weather { get; set; }
        }

        private sealed class Temperature
        {
            public double temp { get; set; }
            public double feels_like { get; set; }
            public int humidity { get; set; }
        }

        private sealed class Wind { public double speed { get; set; } }

        internal sealed class WeekForecast
        {
            public int timezone_offset { get; set; }
            public CurrentForecast current { get; set; }
            public DailyWeather[] daily { get; set; }
        }

        internal sealed class CurrentForecast
        {
            public long dt { get; set; }
            public double temp { get; set; }
            public double feels_like { get; set; }
            public int humidity { get; set; }
            public double wind_speed { get; set; }
            public Condition[] weather { get; set; }
        }

        internal sealed class DailyWeather
        {
            public long dt { get; set; }
            public DayTemperature temp { get; set; }
            public Condition[] weather { get; set; }
        }

        internal sealed class DayTemperature
        {
            public double min { get; set; }
            public double max { get; set; }
        }

        internal sealed class Condition { public string description { get; set; } }
    }
}
