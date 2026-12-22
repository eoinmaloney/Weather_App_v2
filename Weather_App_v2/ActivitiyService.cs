using System.Text.Json;

namespace Weather_App_v2
{
    public class ActivityService
    {
        private string path = Path.Combine(FileSystem.AppDataDirectory, "activities.json");

        public async Task<List<PlannedActivity>> LoadAsync()
        {
            if (!File.Exists(path))
            {
                return new List<PlannedActivity>(); // If no file, create one
            }

            try
            {
                string text = await File.ReadAllTextAsync(path);
                return JsonSerializer.Deserialize<List<PlannedActivity>>(text) ?? new List<PlannedActivity>();
            }
            catch
            {
                return new List<PlannedActivity>(); // If fails start a new list
            }
        }

        public async Task SaveAsync(List<PlannedActivity> activities)
        {
            string text = JsonSerializer.Serialize(activities);
            await File.WriteAllTextAsync(path, text);
        }
    }
}