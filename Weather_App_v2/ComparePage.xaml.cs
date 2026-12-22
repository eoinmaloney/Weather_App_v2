namespace Weather_App_v2;

public partial class ComparePage : ContentPage
{
	public ComparePage()
	{
		InitializeComponent();

		List<City> cities = new Cities().CitiesList;
		FirstCompare.ItemsSource = cities;
		SecondCompare.ItemsSource = cities;
		
	}
    private async Task<SaveData> GetCityWeatherAsync(City city)
    {
		SaveService saveService = new SaveService();
		SaveData saved = await saveService.LoadAsync(city.Name);
		if(saved != null)
		{
			return saved;
		}

        WeatherService service = new WeatherService();
        WeatherResponse weather = await service.GetWeatherAsync(city);
        if (weather == null)
        {
            return null;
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

    private async void Init_City_Changed(object sender, EventArgs e)
    {
        City city = FirstCompare.SelectedItem as City;
        if (city == null) return;

        SaveData data = await GetCityWeatherAsync(city);
        if (data == null)
        {
            await DisplayAlert("No data", "Couldn't load weather for " + city.Name, "OK");
            return;
        }
        LeftSide.BindingContext = data;
    }

    private async void Comp_City_Changed(object sender, EventArgs e)
    {
        City city = SecondCompare.SelectedItem as City;
        if (city == null) return;

        SaveData data = await GetCityWeatherAsync(city);
        if (data == null)
        {
            await DisplayAlert("No data", "Couldn't load weather for " + city.Name, "OK");
            return;
        }
        RightSide.BindingContext = data;
    }

}