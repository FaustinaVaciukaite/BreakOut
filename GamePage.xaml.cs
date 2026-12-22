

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

    private int _level = 1;

    //list stores all the bricks 
    private List<BoxView> _bricks = new List<BoxView>();

     private IDispatcherTimer _gameTimer;

    public GamePage(int level = 1)
    {
        InitializeComponent();

        _level = level;
        LevelLabel.Text = "Level " + _level;

        ApplySettings();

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
            ResetBall();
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
                    Colors.Gold, Colors.MediumSeaGreen,
                    Colors.MediumPurple };

        int rows = _level + 2;

        // Create three rows of five bricks
        //level 1 creates three rows level 2 creates four rows
        //and level three creates five rows
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < 5; col++)
            {
                BoxView brick = new BoxView();

                brick.Color = colours[row];

                // Stronger bricks in levels 2 and 3
                if (_level >= 2 && row == 0)
                {
                    brick.Color = Colors.Gray;
                }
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
                // Grey bricks require two hits
                if (brick.Color == Colors.Gray)
                {
                    brick.Color = Colors.Tomato;
                    _speedY = -_speedY;

                    if (_speedY > 0)
                    {
                        _ballY = brickRect.Bottom;
                    }
                    else
                    {
                        _ballY = brickRect.Top - 20;
                    }

                    break;
                }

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

            await SaveScore();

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

        //increase speed
        _speedX = _level + 3;
        _speedY = _level + 3;

        // Adjust the speed based on difficulty
        if (GameSettings.Difficulty == "Easy")
        {
            _speedX--;
            _speedY--;
        }
        else if (GameSettings.Difficulty == "Hard")
        {
            _speedX += 2;
            _speedY += 2;
        }

        AbsoluteLayout.SetLayoutFlags(Ball,
            AbsoluteLayoutFlags.None);

        AbsoluteLayout.SetLayoutBounds(Ball,
            new Rect(_ballX, _ballY, 20, 20));
    }

    private void ApplySettings()
    {
        // Change the paddle colour
        if (GameSettings.PaddleColour == "White")
        {
            Paddle.Color = Colors.White;
        }
        else if (GameSettings.PaddleColour == "Orange")
        {
            Paddle.Color = Colors.Orange;
        }
        else
        {
            Paddle.Color = Colors.Turquoise;
        }

        // Change the ball colour
        if (GameSettings.BallColour == "Yellow")
        {
            Ball.Color = Colors.Yellow;
        }
        else if (GameSettings.BallColour == "Pink")
        {
            Ball.Color = Colors.Pink;
        }
        else
        {
            Ball.Color = Colors.White;
        }

        // Load the saved background image
        if (File.Exists(FileService.Data.BackgroundImage))
        {
            BackgroundImageSource = FileService.Data.BackgroundImage;
            GameArea.BackgroundColor = Colors.Transparent;
        }
    }
    private async void WinGame()
    {
        _gameTimer.Stop();
        _gameOver = true;

        // Bonus for completing a level without losing lives
        if (_lives == 3)
        {
            _score += 50;
            ScoreLabel.Text = "Score: " + _score;

            await DisplayAlertAsync("Bonus",
                "50 extra points for keeping all your lives!",
                "OK");
        }

        // Save the completed level
        if (_level > FileService.Data.CompletedLevel)
        {
            FileService.Data.CompletedLevel = _level;
        }

        // Unlock the next level
        if (_level < 3 &&
            _level == FileService.Data.UnlockedLevel)
        {
            FileService.Data.UnlockedLevel = _level + 1;
        }

        await SaveScore();

        if (_level < 3)
        {
            bool nextLevel = await DisplayAlertAsync(
                "Level Complete",
                "Your score: " + _score,
                "Next Level", "Cancel");

            if (nextLevel)
            {
                _level++;

                LevelLabel.Text = "Level " + _level;

                OnRestartClicked(this, EventArgs.Empty);
            }
        }
        else
        {
            await DisplayAlertAsync("Congratulations",
                "You completed all three levels!",
                "OK");
        }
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
    private async Task SaveScore()
    {
        // Check for a new overall high score
        if (_score > FileService.Data.HighScore)
        {
            FileService.Data.HighScore = _score;
        }

        // Check for a new best score for this level
        if (_score > FileService.Data.BestScores[_level - 1])
        {
            FileService.Data.BestScores[_level - 1] = _score;
        }

        try
        {
            FileService.SaveData();
        }
        catch
        {
            await DisplayAlertAsync("Error",
                "Unable to save game data", "OK");
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _gameTimer.Stop();
    }
}