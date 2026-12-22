namespace Weather_App_v2;

public partial class LocationsPage : ContentPage
{
	public LocationsPage()
	{
		InitializeComponent();
		CityList.ItemsSource = new Cities().CitiesList; // Initializes the list of cities from the Cities 
    }

	private async void CityList_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		City picked = e.CurrentSelection.FirstOrDefault() as City; // Gets the first selected city from the selection changed event
		if (picked == null) { return; }
		
		Preferences.Set("SelectedCity", picked.Name); // Saves the selected city name to preferences
        await Shell.Current.GoToAsync(".."); // Navigates back to the previous page
    }

    private async void FavouritesButton_Clicked(object sender, EventArgs e)
    {
        City city = (sender as Button).BindingContext as City;

        FavouritesService favouritesService = new FavouritesService();
        List<string> favourites = await favouritesService.LoadAsync();

        if (!favourites.Contains(city.Name))
        {
            favourites.Add(city.Name);
            await favouritesService.SaveAsync(favourites);
            await DisplayAlertAsync("Favourites", city.Name + " added to favourites", "OK");
        }
        else
        {
            await DisplayAlertAsync("Favourites", city.Name + " is already added to favourites", "OK");
        }

    }
}