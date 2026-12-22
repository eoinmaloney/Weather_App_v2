namespace Weather_App_v2;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();
        FahrenheitSwitch.IsToggled = Preferences.Get("UseFahrenheit", false);
        MphSwitch.IsToggled = Preferences.Get("UseMph", false);
        InchSwitch.IsToggled = Preferences.Get("UseInches", false);
    }

    private void Fahrenheit_Toggled(object sender, ToggledEventArgs e)
    {
        Preferences.Set("UseFahrenheit", e.Value); 

    }

    private void Mph_Toggled(object sender, ToggledEventArgs e)
    {
        Preferences.Set("UseMph", e.Value);
    }

    private void Inches_Toggled(object sender, ToggledEventArgs e)
    {
        Preferences.Set("UseInches", e.Value);
    }
}