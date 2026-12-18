
using System.Text.Json.Serialization;

namespace Weather_App_v2
{
    // The response from the weather API, containing current and daily weather information along with their respective units
    public class WeatherResponse
    {
        [JsonPropertyName("current")]
        public CurrentInfo Current { get; set; }

        [JsonPropertyName("daily")]
        public DailyInfo Daily { get; set; }

        [JsonPropertyName("current_units")]
        public CurrentUnits CurrentUnits { get; set; }

        [JsonPropertyName("daily_units")]
        public DailyUnits DailyUnits { get; set; }

    }

    public class CurrentInfo
    {
        [JsonPropertyName("time")]
        public string Time { get; set; }

        [JsonPropertyName("interval")]
        public int? Interval { get; set; }

        [JsonPropertyName("temperature_2m")]
        public double? Temperature2m { get; set; }

        [JsonPropertyName("relative_humidity_2m")]
        public int? RelativeHumidity2m { get; set; }

        [JsonPropertyName("apparent_temperature")]
        public double? ApparentTemperature { get; set; }

        [JsonPropertyName("precipitation")]
        public double? Precipitation { get; set; }

        [JsonPropertyName("weather_code")]
        public int? WeatherCode { get; set; }

        [JsonPropertyName("wind_speed_10m")]
        public double? WindSpeed10m { get; set; }
    }

    public class DailyInfo
    {
        [JsonPropertyName("time")]
        public List<DateTime> Time { get; set; }

        [JsonPropertyName("weather_code")]
        public List<int?> WeatherCode { get; set; }

        [JsonPropertyName("temperature_2m_max")]
        public List<double?> Temperature2mMax { get; set; }

        [JsonPropertyName("temperature_2m_min")]
        public List<double?> Temperature2mMin { get; set; }

        [JsonPropertyName("precipitation_probability_max")]
        public List<int?> PrecipitationProbability { get; set; }
    }

    public class CurrentUnits
    {
        [JsonPropertyName("time")]
        public string TimeUnit { get; set; }

        [JsonPropertyName("interval")]
        public string IntervalUnit { get; set; }

        [JsonPropertyName("temperature_2m")]
        public string Temperature2mUnit { get; set; }

        [JsonPropertyName("relative_humidity_2m")]
        public string RelativeHumidity2mUnit { get; set; }

        [JsonPropertyName("apparent_temperature")]
        public string ApparentTemperatureUnit { get; set; }

        [JsonPropertyName("precipitation")]
        public string PrecipitationUnit { get; set; }

        [JsonPropertyName("weather_code")]
        public string WeatherCodeUnit { get; set; }

        [JsonPropertyName("wind_speed_10m")]
        public string WindSpeed10mUnit { get; set; }

    }

    public class DailyUnits
    {
        [JsonPropertyName("time")]
        public string TimeUnit { get; set; }

        [JsonPropertyName("weather_code")]
        public string WeatherCodeUnit { get; set; }

        [JsonPropertyName("temperature_2m_max")]
        public string Temperature2mMaxUnit { get; set; }

        [JsonPropertyName("temperature_2m_min")]
        public string Temperature2mMinUnit { get; set; }

        [JsonPropertyName("precipitation_probability_max")]
        public string PrecipitationProbabilityUnit { get; set; }
    }
}
