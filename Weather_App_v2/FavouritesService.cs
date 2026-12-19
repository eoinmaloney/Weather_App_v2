using System;
using System.Text.Json;

namespace Weather_App_v2
{
    
    public class FavouritesService
    {
	    private string path = Path.Combine(FileSystem.AppDataDirectory, "favourites.json"); // Path to the favourites.json file

        public async Task<List<string>> LoadAsync()
	    {
		    try
		    {
                if (File.Exists(path)) // Checks if the favourites.json file exists
                {
                    string json = await File.ReadAllTextAsync(path); // Reads the contents of the favourites.json file asynchronously
                    return JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>(); // Deserializes the JSON content into a list of strings, returns an empty list if deserialization fails
                }
                return new List<string>(); // Returns an empty list if the favourites.json file does not exist
            }
            catch (Exception ex)
            {
                return new List<string>(); // Returns an empty list if an error occurs while loading the favourites which prevents crashing the app
            }
        }

        public async Task SaveAsync(List<string> favourites) // Saves the list of favourite cities to the favourites.json file asynchronously
        {
            string json = JsonSerializer.Serialize(favourites);
            await File.WriteAllTextAsync(path, json); // Writes the JSON content to the favourites.json file asynchronously
        }
    }

}
