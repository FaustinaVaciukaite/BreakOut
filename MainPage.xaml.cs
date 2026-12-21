namespace FaustinaValciukaiteProjectCross
{
    public partial class MainPage : ContentPage
    {
     
        public MainPage()
        {
            InitializeComponent();
        }
        private async void OnPlayClicked(object sender, EventArgs e)
        {
            await DisplayAlertAsync("Play", "Start Game", "OK");
        }

        private async void OnLevelClicked(object sender, EventArgs e)
        {
            await DisplayAlertAsync("Levels", "Select Level", "OK");
        }

        private async void OnScoresClicked(object sender, EventArgs e)
        {
            await DisplayAlertAsync("Scores", "High Scores", "OK");
        }

        private async void OnSettingsClicked(object sender, EventArgs e)
        {
            await DisplayAlertAsync("Settings", "Game Settings", "OK");
        }

    }
}
