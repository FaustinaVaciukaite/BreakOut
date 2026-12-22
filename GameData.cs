using System;
using System.Collections.Generic;
using System.Text;

namespace FaustinaValciukaiteProject
{
    public class GameData
    {
        //get and set to allow us to read and change properties
        public int HighScore { get; set; } = 0;
        public int UnlockedLevel { get; set; } = 1;
        public int CompletedLevel { get; set; } = 0;

        public int[] BestScores { get; set; } = new int[3];

        public string Difficulty { get; set; } = "Normal";
        public string PaddleColour { get; set; } = "Turquoise";
        public string BallColour { get; set; } = "White";
        public string BackgroundImage { get; set; } = "";
    }
}
