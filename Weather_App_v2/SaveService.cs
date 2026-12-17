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
        public async Task SaveAsync(SaveData data)
        {
            string path = Path.Combine(FileSystem.AppDataDirectory, $"{data.City.Name}.json"); // Directory to the save file of each specific city
            string text = JsonSerializer.Serialize(data);
            await File.WriteAllTextAsync(path, text);
        }

        public async Task<SaveData> LoadAsync(string cityName)
        {
            string path = Path.Combine(FileSystem.AppDataDirectory, $"{cityName}.json"); // Directory to the save file of each specific city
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
