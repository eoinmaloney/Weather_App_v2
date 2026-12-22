namespace Weather_App_v2;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();
        FahrenheitSwitch.IsToggled = Preferences.Get("UseFahrenheit", false);
    }

    private void Fahrenheit_Toggled(object sender, ToggledEventArgs e)
    {
        Preferences.Set("UseFahrenheit", e.Value); 
    }
}