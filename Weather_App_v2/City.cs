using System;
using System.Collections.Generic;
using System.Text;

namespace Weather_App_v2
{
    public class City // Represents a city with its name, latitude, and longitude
    {
        public string Name { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }
    public class Cities
    {
        public List<City> CitiesList { get; set; } = new List<City> // Initializes a list of cities with their names, latitudes, and longitudes
        {
            new City { Name = "Dublin", Latitude = 53.349804, Longitude = -6.260310 },
            new City { Name = "Galway", Latitude = 53.270668, Longitude = -9.056790 },
            new City { Name = "Cork", Latitude = 51.896893, Longitude = -8.486316 },
            new City { Name = "Donegal", Latitude = 54.654900, Longitude = -8.104097 },
            new City { Name = "Westmeath", Latitude = 53.5224, Longitude = -7.3378 }
        };

    }
}
