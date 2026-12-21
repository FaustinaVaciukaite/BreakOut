using Microsoft.Maui.Layouts;

namespace FaustinaValciukaiteProjectCross;

public partial class GamePage : ContentPage
{
    double ballX;
    double ballY;
    double speedX = 4;
    double speedY = 4;

    IDispatcherTimer gameTimer;

    public GamePage()
    {
        InitializeComponent();

        gameTimer = Dispatcher.CreateTimer();
        gameTimer.Interval = TimeSpan.FromMilliseconds(16);
        gameTimer.Tick += MoveBall;
    }

    private void OnStartClicked(object sender, EventArgs e)
    {
        if (ballX == 0 && ballY == 0)
        {
            ballX = GameArea.Width / 2;
            ballY = GameArea.Height / 2;
        }

        AbsoluteLayout.SetLayoutFlags(Ball,
            AbsoluteLayoutFlags.None);

        gameTimer.Start();
    }

    private void OnPauseClicked(object sender, EventArgs e)
    {
        gameTimer.Stop();
    }

    private void MoveBall(object sender, EventArgs e)
    {
        // Move the ball
        ballX += speedX;
        ballY += speedY;

        // Bounce off the left and right walls
        if (ballX <= 0 || ballX + 20 >= GameArea.Width)
        {
            speedX = -speedX;
        }

        // Bounce off the top and bottom walls
        if (ballY <= 0 || ballY + 20 >= GameArea.Height)
        {
            speedY = -speedY;
        }

        // Update the position of the ball
        AbsoluteLayout.SetLayoutBounds(Ball,
            new Rect(ballX, ballY, 20, 20));
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        gameTimer.Stop();
    }
}