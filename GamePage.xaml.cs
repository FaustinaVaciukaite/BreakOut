using Microsoft.Maui.Layouts;

namespace FaustinaValciukaiteProjectCross;

public partial class GamePage : ContentPage
{
    double ballX;
    double ballY;
    double speedX = 4;
    double speedY = 4;
    double paddleX;
    double paddleStartX;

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

        // Check if the ball hits the paddle
        if (speedY > 0 &&
            ballY + 20 >= Paddle.Y &&
            ballY < Paddle.Y &&
            ballX + 20 >= Paddle.X &&
            ballX <= Paddle.X + 100)
        {
            ballY = Paddle.Y - 20;
            speedY = -speedY;
        }
        // Update the position of the ball
        AbsoluteLayout.SetLayoutBounds(Ball,
            new Rect(ballX, ballY, 20, 20));
    }

    private void OnPaddleMoved(object sender, PanUpdatedEventArgs e)
{
    if (e.StatusType == GestureStatus.Started)
    {
        paddleStartX = Paddle.X;
    }

    if (e.StatusType == GestureStatus.Running)
    {
        paddleX = paddleStartX + e.TotalX;

        // Keep the paddle inside the game area
        if (paddleX < 0)
        {
            paddleX = 0;
        }

        if (paddleX + 100 > GameArea.Width)
        {
            paddleX = GameArea.Width - 100;
        }

        double paddleY = Paddle.Y;

        AbsoluteLayout.SetLayoutFlags(Paddle,
            AbsoluteLayoutFlags.None);

        AbsoluteLayout.SetLayoutBounds(Paddle,
            new Rect(paddleX, paddleY, 100, 15));
    }
}
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        gameTimer.Stop();
    }
}