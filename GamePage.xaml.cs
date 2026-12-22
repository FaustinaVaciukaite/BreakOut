
using Microsoft.Maui.Layouts;
using static Microsoft.Maui.ApplicationModel.Permissions;

namespace FaustinaValciukaiteProject;

public partial class GamePage : ContentPage
{
    private double _ballX;
    private double _ballY;
    private double _speedX = 4;
    private double _speedY = 4;
    private double _paddleX;
    private double _paddleStartX;
    private int score = 0;
    private bool bricksCreated = false;

    //list stores all the bricks 
    List<BoxView> bricks = new List<BoxView>();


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
        if (GameArea.Width <= 40 || GameArea.Height <= 100)
        {
            return;
        }

        if (!bricksCreated)
        {
            CreateBricks();
            bricksCreated = true;
        }

        if (_ballX == 0 && _ballY == 0)
        {
            _ballX = GameArea.Width / 2;
            _ballY = GameArea.Height / 2;
        }

        AbsoluteLayout.SetLayoutFlags(Ball,
            AbsoluteLayoutFlags.None);

        gameTimer.Start();
    }

    private void OnPauseClicked(object sender, EventArgs e)
    {
        gameTimer.Stop();
    }

    private void MoveBall(object? sender, EventArgs e)
    {
        // Move the ball
        _ballX += _speedX;
        _ballY += _speedY;

        // Bounce off the left and right walls
        if (_ballX <= 0 || _ballX + 20 >= GameArea.Width)
        {
            _speedX = -_speedX;
        }

        // Bounce off the top and bottom walls
        if (_ballY <= 0 || _ballY + 20 >= GameArea.Height)
        {
            _speedY = -_speedY;
        }

        // Check if the ball hits the paddle
        if (_speedY > 0 &&
            _ballY + 20 >= Paddle.Y &&
            _ballY < Paddle.Y &&
            _ballX + 20 >= Paddle.X &&
            _ballX <= Paddle.X + 100)
        {
            _ballY = Paddle.Y - 20;
            _speedY = -_speedY;
        }

        CheckBrickCollision();

        // Update the position of the ball
        AbsoluteLayout.SetLayoutBounds(Ball,
            new Rect(_ballX, _ballY, 20, 20));
    }

    private void OnPaddleMoved(object sender, PanUpdatedEventArgs e)
    {
        if (e.StatusType == GestureStatus.Started)
        {
            _paddleStartX = Paddle.X;
        }

        if (e.StatusType == GestureStatus.Running)
        {
            _paddleX = _paddleStartX + e.TotalX;

            // Keep the paddle inside the game area
            if (_paddleX < 0)
            {
                _paddleX = 0;
            }

            if (_paddleX + 100 > GameArea.Width)
            {
                _paddleX = GameArea.Width - 100;
            }

            double paddleY = Paddle.Y;

            AbsoluteLayout.SetLayoutFlags(Paddle,
                AbsoluteLayoutFlags.None);

            AbsoluteLayout.SetLayoutBounds(Paddle,
                new Rect(_paddleX, paddleY, 100, 15));
        }
    }

    private void CreateBricks()
    {
        double brickWidth = (GameArea.Width - 40) / 5;

        Color[] colours = { Colors.Tomato, Colors.Orange,
                        Colors.Gold };

        // Create three rows of five bricks
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 5; col++)
            {
                BoxView brick = new BoxView();

                brick.Color = colours[row];
                brick.CornerRadius = 3;

                double x = 10 + col * (brickWidth + 5);
                double y = 10 + row * 25;

                AbsoluteLayout.SetLayoutBounds(brick,
                    new Rect(x, y, brickWidth, 20));

                //displays the brick
                GameArea.Children.Add(brick);
                //stores it in the list
                bricks.Add(brick);
            }
        }
    }

    private void CheckBrickCollision()
    {
        Rect ballRect = new Rect(_ballX, _ballY, 20, 20);

        for (int i = 0; i < bricks.Count; i++)
        {
            BoxView brick = bricks[i];

            Rect brickRect =
                AbsoluteLayout.GetLayoutBounds(brick);

            // Check if the ball touches a brick
            if (ballRect.IntersectsWith(brickRect))
            {
                //removes brick from screen
                GameArea.Children.Remove(brick);
                //removes brick from list
                bricks.RemoveAt(i);

                _speedY = -_speedY;

                score += 10;
                ScoreLabel.Text = "Score: " + score;

                break;
            }
        }
    }
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        gameTimer.Stop();
    }
}