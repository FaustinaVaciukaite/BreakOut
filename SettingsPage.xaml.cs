namespace FaustinaValciukaiteProject;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();

        DifficultyPicker.SelectedItem = GameSettings.Difficulty;
        PaddlePicker.SelectedItem = GameSettings.PaddleColour;
        BallPicker.SelectedItem = GameSettings.BallColour;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        // Store the selected settings
        GameSettings.Difficulty =
            DifficultyPicker.SelectedItem.ToString();

        GameSettings.PaddleColour =
            PaddlePicker.SelectedItem.ToString();

        GameSettings.BallColour =
            BallPicker.SelectedItem.ToString();

        await DisplayAlertAsync("Settings",
            "Settings saved successfully", "OK");

        //returns user to previous page
        await Navigation.PopAsync();
    }
}