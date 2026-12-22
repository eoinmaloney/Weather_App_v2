namespace Weather_App_v2
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            SizeChanged += OnPageSizeChanged; // Size changed event adds OnPageSizeChanged method from below
            
        }

        private void OnPageSizeChanged(object? sender, EventArgs e) // Event handler for the SizeChanged event which is triggered when the size of the page changes
        {
            
            bool narrow = this.Width < 600; // If the width of the page is less than 600 then narrow is true, else false

            Grid.SetColumnSpan(TodayGroup, narrow ? 2 : 1); // If narrow is true then TodayGroup will span 2 columns

            Grid.SetRow(UpcomingGroup, narrow ? 2 : 1); // If narrow is true then UpcomingGroup will be in row 2
            Grid.SetColumn(UpcomingGroup, narrow ? 0 : 1); // If narrow is true then UpcomingGroup will be in column 0
            Grid.SetColumnSpan(UpcomingGroup, narrow ? 2 : 1); // If narrow is true then UpcomingGroup will span 2 columns

        }

        private async void Locations_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("locations");
        }

        private async void Compare_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("compare");
        }

        private async void Settings_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("settings");
        }

        private async void Activities_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("activities");
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing(); // Initalises when page appears
            await LoadFavouritesAsync();
            await LoadWeatherAsync();
            await LoadActivitiesAsync();
        }

        private async void Favourite_Clicked(object sender, EventArgs e)
        {
            string cityName = (sender as Button).Text;
            Preferences.Set("SelectedCity", cityName);
            await LoadWeatherAsync();
        }

        private async Task LoadWeatherAsync()
        {
            LoadingIndicator.IsVisible = true; // Shows the loading indicator while fetching weather data
            LoadingIndicator.IsRunning = true; // Starts the loading indicator while fetching weather 

            void LabelUpdater(int code)
            {
                var (description, icon) = GetWeatherDescription(code);
                WeatherDescriptionLabel.Text = description;
                WeatherIconLabel.Text = icon;
            }

            try
            {
                await Task.Delay(500); // Delay to allow the UI to render before fetching weather data

                await LoadFavouritesAsync();

                Cities cities = new Cities();

                string selectedCityName = Preferences.Get("SelectedCity", null); // Retrieves the selected city name from preferences, sets null to default if no city is selected
                City current = cities.CitiesList[0];

                foreach (City city in cities.CitiesList)
                {
                    if (city.Name == selectedCityName)
                    {
                        current = city;
                        break;
                    }
                }

                SaveService saveService = new SaveService();
                SaveData saved = await saveService.LoadAsync(current.Name);   // 1. Load the selected city

                WeatherResponse weather = null;

                if (saved != null && (DateTime.Now - saved.ReceivedAt).TotalMinutes < 30)
                {
                    // 2. Recent save: use it if age is less than 30 minutes

                    weather = new WeatherResponse
                    {
                        Current = saved.CurrentInfo,
                        CurrentUnits = saved.CurrentUnits,
                        Daily = saved.DailyInfo,
                        DailyUnits = saved.DailyUnits
                    };
                    BindingContext = saved;

                }
                else
                {
                    // 3. No recent save: fetch
                    WeatherService service = new WeatherService();
                    weather = await service.GetWeatherAsync(current);

                    if (weather != null)
                    {

                        // 4. Fetched successfully: save it with the new time
                        SaveData saveData = new SaveData
                        {
                            City = current,
                            CurrentInfo = weather.Current,
                            CurrentUnits = weather.CurrentUnits,
                            DailyInfo = weather.Daily,
                            DailyUnits = weather.DailyUnits,
                            ReceivedAt = DateTime.Now
                        };

                        BindingContext = saveData;
                        await saveService.SaveAsync(saveData);

                    }
                    else if (saved != null)
                    {
                        // 5. Fetch failed but an old save exists: use it
                        weather = new WeatherResponse
                        {
                            Current = saved.CurrentInfo,
                            CurrentUnits = saved.CurrentUnits,
                            Daily = saved.DailyInfo,
                            DailyUnits = saved.DailyUnits
                        };
                        BindingContext = saved;

                    }
                }

                if (weather == null)
                {
                    await DisplayAlertAsync("Error", "Unable to retrieve weather data.", "OK");
                    return;
                }
                LabelUpdater(weather.Current.WeatherCode ?? -1); // -1 isnt a valid code, so it will return "Unknown" if the code is null
            }
            finally
            {
                LoadingIndicator.IsVisible = false; // Always hides the loading indicator once weather data is retrieved
                LoadingIndicator.IsRunning = false;
            }
        }

        private async Task LoadFavouritesAsync()
        {
            FavouritesService favouritesService = new FavouritesService();
            List<string> favourites = await favouritesService.LoadAsync();

            FavouritesGrid.Children.Clear(); // Removes overlapping elements

            int gridIndex = 0;

            foreach (string favourite in favourites)
            {
                Button button = new Button { Text = favourite};
                button.FontSize = 15;
                button.BackgroundColor = (Color)Resources["Accent"];
                button.Clicked += Favourite_Clicked;
                Grid.SetColumn(button, gridIndex);
                FavouritesGrid.Children.Add(button);
                gridIndex++;
            }
        }

        private async Task LoadActivitiesAsync()
        {
            List<PlannedActivity> activities = await new ActivityService().LoadAsync();
            ActivityPreview.Children.Clear();

            foreach (PlannedActivity activity in activities)
            {
                if (activity.Date.Date < DateTime.Today) continue;   // Skip past days

                string forecast = "No forecast available";
                foreach (City city in new Cities().CitiesList)
                {
                    if (city.Name != activity.CityName) continue;

                    SaveData data = await new WeatherService().GetCityWeatherAsync(city);
                    if (data == null) continue;

                    // Find the forecast day that matches the activity's date
                    for (int i = 0; i < data.DailyInfo.Time.Count; i++)
                    {
                        if (data.DailyInfo.Time[i].Date == activity.Date.Date)
                        {
                            var (description, icon) = GetWeatherDescription(data.DailyInfo.WeatherCode[i] ?? -1);
                            var rain = data.DailyInfo.PrecipitationProbability[i];
                            forecast = $"{icon} {description}, {data.DailyInfo.Temperature2mMax[i]}°, rain {rain}%";
                            if (rain >= 50)
                            {
                                forecast += " ⚠️ Rain likely!";
                            }
                        }
                    }
                }

                Label label = new Label();
                label.Text = $"{activity.Name}, {activity.CityName}, {activity.Date:ddd d MMM}\n{forecast}";
                label.TextColor = (Color)Resources["MainText"];
                ActivityPreview.Children.Add(label);
            }
        }

        public (string description, string icon) GetWeatherDescription(int code) // In reference to the weather codes from the Open Metro API documentation
        {
            switch (code)
            {
                case 0:
                    return ("Clear sky", "☀️");
                case 1:
                    return ("Mainly clear", "🌤️");
                case 2:
                    return ("Partly cloudy", "⛅");
                case 3:
                    return ("Overcast", "☁️");
                case 45:
                    return ("Fog", "🌫️");
                case 48:
                    return ("Depositing rime fog", "🌫️");
                case 51:
                    return ("Light drizzle", "🌦️");
                case 53:
                    return ("Moderate drizzle", "🌧️");
                case 55:
                    return ("Dense drizzle", "🌧️");
                case 56:
                    return ("Light freezing drizzle", "🌨️");
                case 57:
                    return ("Moderate freezing drizzle", "🌧️");
                case 61:
                    return ("Slight rain", "🌦️");
                case 63:
                    return ("Moderate rain", "🌧️");
                case 65:
                    return ("Heavy rain", "🌨️");
                case 66:
                    return ("Light freezing rain", "🌨️");
                case 67:
                    return ("Moderate freezing rain", "🌧️");
                case 71:
                    return ("Slight snow fall", "🌨️");
                case 73:
                    return ("Moderate snow fall", "🌨️");
                case 75:
                    return ("Heavy snow fall", "🌨️");
                case 77:
                    return ("Snow grains", "🌨️");
                case 80:
                    return ("Slight rain showers", "🌦️");
                case 81:
                    return ("Moderate rain showers", "🌧️");
                case 82:
                    return ("Heavy rain showers", "⛈️");
                case 85:
                    return ("Slight snow showers", "🌨️");
                case 86:
                    return ("Heavy snow showers", "🌨️");
                case 95:
                    return ("Thunderstorm", "⛈️");
                case 96:
                    return ("Thunderstorm with slight hail", "⛈️");
                case 97:
                    return ("Thunderstorm with heavy hail", "⛈️");
                case 99:
                    return ("Thunderstorm with hail", "⛈️");
                default:
                    return ("Unknown", "❓");
            }

        }


    }
}
