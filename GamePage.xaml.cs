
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
    private int _score = 0;
    private bool _bricksCreated = false;
    private int _lives = 3;
    private bool _gameOver = false;

    //list stores all the bricks 
    private List<BoxView> _bricks = new List<BoxView>();

     private IDispatcherTimer _gameTimer;

    public GamePage()
    {
        InitializeComponent();

        _gameTimer = Dispatcher.CreateTimer();
        _gameTimer.Interval = TimeSpan.FromMilliseconds(16);
        _gameTimer.Tick += MoveBall;
    }

    private void OnStartClicked(object sender, EventArgs e)
    {

        if (_gameOver)
        {
            return;
        }

        if (GameArea.Width <= 40 || GameArea.Height <= 100)
        {
            return;
        }

        if (!_bricksCreated)
        {
            CreateBricks();
            _bricksCreated = true;
        }

        if (_ballX == 0 && _ballY == 0)
        {
            _ballX = GameArea.Width / 2;
            _ballY = GameArea.Height / 2;
        }

        AbsoluteLayout.SetLayoutFlags(Ball,
            AbsoluteLayoutFlags.None);

        _gameTimer.Start();
    }

    private void OnPauseClicked(object sender, EventArgs e)
    {
        _gameTimer.Stop();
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

        // Bounce off the top 
        if (_ballY <= 0)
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

        //lose a life if the player misses the paddle
        if (_ballY + 20 >= GameArea.Height)
        {
            LoseLife();
            return;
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
                _bricks.Add(brick);
            }
        }
    }

    private void CheckBrickCollision()
    {
        Rect ballRect = new Rect(_ballX, _ballY, 20, 20);

        for (int i = 0; i < _bricks.Count; i++)
        {
            BoxView brick = _bricks[i];

            Rect brickRect =
                AbsoluteLayout.GetLayoutBounds(brick);

            // Check if the ball touches a brick
            if (ballRect.IntersectsWith(brickRect))
            {
                //removes brick from screen
                GameArea.Children.Remove(brick);
                //removes brick from list
                _bricks.RemoveAt(i);

                _speedY = -_speedY;

                _score += 10;
                ScoreLabel.Text = "Score: " + _score;

                break;
            }

        }
        // Check if all bricks have been destroyed
        if (_bricks.Count == 0)
        {
            WinGame();
        }
    }
    private async void LoseLife()
    {
        _lives--;
        LivesLabel.Text = "Lives: " + _lives;

        _gameTimer.Stop();

        if (_lives == 0)
        {
            _gameOver = true;

            await DisplayAlertAsync("Game Over",
                "Your score: " + _score, "OK");
        }
        else
        {
            ResetBall();
        }
    }
    private void ResetBall()
    {
        _ballX = (GameArea.Width - 20) / 2;
        _ballY = (GameArea.Height - 20) / 2;

        _speedX = 4;
        _speedY = 4;

        AbsoluteLayout.SetLayoutFlags(Ball,
            AbsoluteLayoutFlags.None);

        AbsoluteLayout.SetLayoutBounds(Ball,
            new Rect(_ballX, _ballY, 20, 20));
    }

    private async void WinGame()
    {
        _gameTimer.Stop();
        _gameOver = true;

        await DisplayAlertAsync("Level Complete",
            "Your score: " + _score, "OK");
    }

    private void OnRestartClicked(object sender, EventArgs e)
    {
        _gameTimer.Stop();

        // Remove the remaining bricks
        foreach (BoxView brick in _bricks)
        {
            GameArea.Children.Remove(brick);
        }

        _bricks.Clear();

        // Reset the game variables
        _score = 0;
        _lives = 3;
        _gameOver = false;
        _bricksCreated = false;

        ScoreLabel.Text = "Score: 0";
        LivesLabel.Text = "Lives: 3";

        ResetBall();
    }
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _gameTimer.Stop();
    }
}