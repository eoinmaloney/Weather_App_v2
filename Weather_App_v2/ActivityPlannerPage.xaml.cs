namespace Weather_App_v2;

public partial class ActivityPlannerPage : ContentPage
{
	public ActivityPlannerPage()
    {
        InitializeComponent();
        CityPicker.ItemsSource = new Cities().CitiesList;
        ActivityDate.MinimumDate = DateTime.Today;
        ActivityDate.MaximumDate = DateTime.Today.AddDays(6);   // the forecast covers 7 days
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        ActivityList.ItemsSource = await new ActivityService().LoadAsync();
    }

    private async void Add_Clicked(object sender, EventArgs e)
    {
        City city = CityPicker.SelectedItem as City;
        if (string.IsNullOrWhiteSpace(NameEntry.Text) || city == null)
        {
            await DisplayAlertAsync("Missing details", "Enter a name and pick a city.", "OK");
            return;
        }

        PlannedActivity activity = new PlannedActivity
        {
            Name = NameEntry.Text,
            Date = ActivityDate.Date ?? DateTime.Today,
            CityName = city.Name
        };

        ActivityService service = new ActivityService();
        List<PlannedActivity> activities = await service.LoadAsync();
        activities.Add(activity);
        await service.SaveAsync(activities);

        ActivityList.ItemsSource = activities;
        NameEntry.Text = "";
    }
}