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
    

    private async void Init_City_Changed(object sender, EventArgs e)
    {
        City city = FirstCompare.SelectedItem as City;
        if (city == null) return;

        SaveData data = await new WeatherService().GetCityWeatherAsync(city);
        if (data == null)
        {
            await DisplayAlertAsync("No data", "Couldn't load weather for " + city.Name, "OK");
            return;
        }
        LeftSide.BindingContext = data;
    }

    private async void Comp_City_Changed(object sender, EventArgs e)
    {
        City city = SecondCompare.SelectedItem as City;
        if (city == null) return;

        SaveData data = await new WeatherService().GetCityWeatherAsync(city);
        if (data == null)
        {
            await DisplayAlertAsync("No data", "Couldn't load weather for " + city.Name, "OK");
            return;
        }
        RightSide.BindingContext = data;
    }

}