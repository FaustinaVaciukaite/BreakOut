namespace FaustinaValciukaiteProject;

public partial class HighScoresPage : ContentPage
{
    public HighScoresPage()
    {
        InitializeComponent();

        HighScoreLabel.Text =
            FileService.Data.HighScore.ToString();

        Level1Score.Text =
            "Level 1: " + FileService.Data.BestScores[0];

        Level2Score.Text =
            "Level 2: " + FileService.Data.BestScores[1];

        Level3Score.Text =
            "Level 3: " + FileService.Data.BestScores[2];
    }
}