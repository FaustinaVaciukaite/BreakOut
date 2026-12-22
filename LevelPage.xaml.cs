namespace FaustinaValciukaiteProject;

public partial class LevelPage : ContentPage
{
    public LevelPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Disable levels that have not been unlocked
        Level2Button.IsEnabled =
            FileService.Data.UnlockedLevel >= 2;

        Level3Button.IsEnabled =
            FileService.Data.UnlockedLevel >= 3;
    }

    private async void OnLevel1Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new GamePage(1));
    }

    private async void OnLevel2Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new GamePage(2));
    }

    private async void OnLevel3Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new GamePage(3));
    }
}