namespace Weather_App_v2
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("locations", typeof(LocationsPage));
            Routing.RegisterRoute("compare", typeof(ComparePage));
            Routing.RegisterRoute("settings", typeof(SettingsPage));
            Routing.RegisterRoute("activities", typeof(ActivityPlannerPage));
        }

       
    }
}
