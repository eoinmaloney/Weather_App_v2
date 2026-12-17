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

        protected override async void OnAppearing()
        {
            base.OnAppearing(); // Initalises when page appears

            await Task.Delay(500); // Delay to allow the UI to render before fetching weather data

            Cities cities = new Cities();
            City first = cities.CitiesList.FirstOrDefault();

            SaveService saveService = new SaveService();
            SaveData saved = await saveService.LoadAsync(first.Name);   // 1. Load first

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
                weather = await service.GetWeatherAsync(first);

                if (weather != null)
                {
                    
                    // 4. Fetched successfully: save it with the new time
                    SaveData saveData = new SaveData
                    {
                        City = first,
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
                await DisplayAlert("Error", "Unable to retrieve weather data.", "OK");
                return;
            }
          
        }


    }
}
