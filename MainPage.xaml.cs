namespace FaustinaValciukaiteProject;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();

        //load the saved information when main page is created
        FileService.LoadData();

        GameSettings.Difficulty = FileService.Data.Difficulty;
        GameSettings.PaddleColour = FileService.Data.PaddleColour;
        GameSettings.BallColour = FileService.Data.BallColour;
    }
    private async void OnPlayClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new GamePage());
    }

    private async void OnLevelClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new LevelPage());
    }

    private async void OnScoresClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new HighScoresPage());

    }

    private async void OnSettingsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SettingsPage());
    }
}
