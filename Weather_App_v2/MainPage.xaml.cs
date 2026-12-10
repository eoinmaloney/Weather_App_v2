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
    }
}
