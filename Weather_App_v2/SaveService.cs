using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Weather_App_v2
{
    public class SaveData
    {
        public City City { get; set; }
        public CurrentInfo CurrentInfo { get; set; }
        public CurrentUnits CurrentUnits { get; set; }
        public DailyInfo DailyInfo { get; set; }
        public DailyUnits DailyUnits { get; set; }
        public DateTime ReceivedAt { get; set; }
    }

    // Load returns null if the file does not exist

    public class SaveService
    {
        private string GetPath(string cityName)
        {
            string fileName = cityName;
            if (Preferences.Get("UseFahrenheit", false))
            {
                fileName += "_F";
            }
            if (Preferences.Get("UseMph", false))
            {
                fileName += "_mph";
            }
            if (Preferences.Get("UseInches", false))
            {
                fileName += "_inch";
            }
            return Path.Combine(FileSystem.AppDataDirectory, fileName + ".json");
        }
        public async Task SaveAsync(SaveData data)
        {
            string path = GetPath(data.City.Name);
            string text = JsonSerializer.Serialize(data);
            await File.WriteAllTextAsync(path, text);
        }

        public async Task<SaveData> LoadAsync(string cityName)
        {
            string path = GetPath(cityName); 
            if (!File.Exists(path))
                return null;

            try
            {
                string text = await File.ReadAllTextAsync(path);
                SaveData data = JsonSerializer.Deserialize<SaveData>(text);
                return data;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading save data for {cityName}: {ex.Message}");
                return null;
            }
            
            }

    }



}
