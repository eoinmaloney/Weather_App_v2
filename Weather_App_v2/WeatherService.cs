using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Weather_App_v2
{
    public class WeatherService
    {
        public async Task<WeatherResponse> GetWeatherAsync(City city)
        {
            string url = $"https://api.open-meteo.com/v1/forecast?latitude={city.Latitude}&longitude={city.Longitude}&current=temperature_2m,relative_humidity_2m,apparent_temperature,precipitation,weather_code,wind_speed_10m&daily=weather_code,temperature_2m_max,temperature_2m_min,precipitation_probability_max&timezone=auto";
            if (Preferences.Get("UseFahrenheit", false))
            {
                url += "&temperature_unit=fahrenheit";
            }
            if (Preferences.Get("UseMph", false))
            {
                url += "&wind_speed_unit=mph";
            }
            if (Preferences.Get("UseInches", false))
            {
                url += "&precipitation_unit=inch";
            }
            try
            {
                HttpClient client = new HttpClient();
                HttpResponseMessage response = await client.GetAsync(url);

                if(!response.IsSuccessStatusCode)
                {
                    return null;
                }

                string text = await response.Content.ReadAsStringAsync();
                WeatherResponse weather = JsonSerializer.Deserialize<WeatherResponse>(text);
                return weather;
            }
            catch
            {
                return null;
            }
        }

        public async Task<SaveData> GetCityWeatherAsync(City city)
        {
            SaveService saveService = new SaveService();
            SaveData saved = await saveService.LoadAsync(city.Name);

            // Saved less than 30 minutes ago, use it
            if (saved != null && DateTime.Now - saved.ReceivedAt < TimeSpan.FromMinutes(30))
            {
                return saved;
            }

            WeatherResponse weather = await GetWeatherAsync(city);
            if (weather == null)
            {
                return saved;   // No internet, use the old save (null if there isn't one)
            }

            SaveData saveData = new SaveData
            {
                City = city,
                CurrentInfo = weather.Current,
                CurrentUnits = weather.CurrentUnits,
                DailyInfo = weather.Daily,
                DailyUnits = weather.DailyUnits,
                ReceivedAt = DateTime.Now
            };
            await saveService.SaveAsync(saveData);
            return saveData;
        }
    }
}
