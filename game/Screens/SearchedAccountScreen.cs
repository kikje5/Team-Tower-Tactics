using Microsoft.Xna.Framework;
using Blok3Game.Engine.UI;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.JSON;
using System;
using Blok3Game.Engine.Settings;
using Blok3Game.Engine;
using Blok3Game.Engine.Helpers;

namespace Blok3Game.GameStates
{
    public class SearchedAccountStatsscreen : GameObjectList
    {
        //public string name;
        private Button _backButton;
        private TextGameObject _usernameText;
        private TextGameObject _winText;
        private TextGameObject _lossText;
        private TextGameObject _playedText;

        private int _wins = 0;
        private int _losses = 0;
        private int _played = 0;
        public string Name = "";

        public SearchedAccountStatsscreen() : base()
        {
            // Add Label for usernameBar
            _usernameText = new TextGameObject("Fonts/SpriteFont", 1, "usernameLabel");
            _usernameText.Position = new Vector2(GameEnvironment.Screen.X / 2 - 150, GameEnvironment.Screen.Y / 2 - 70);
            _usernameText.Color = Color.White;
            _usernameText.Text = "Username";
            Add(_usernameText);

            _winText = new TextGameObject("Fonts/SpriteFont", 1, "usernameLabel");
            _winText.Position = new Vector2(GameEnvironment.Screen.X / 2 - 150, GameEnvironment.Screen.Y / 2 - 40);
            _winText.Color = Color.White;
            _winText.Text = "Wins:";
            Add(_winText);

            _lossText = new TextGameObject("Fonts/SpriteFont", 1, "usernameLabel");
            _lossText.Position = new Vector2(GameEnvironment.Screen.X / 2 - 150, GameEnvironment.Screen.Y / 2 - 10);
            _lossText.Color = Color.White;
            _lossText.Text = "Losses:";
            Add(_lossText);

            _playedText = new TextGameObject("Fonts/SpriteFont", 1, "usernameLabel");
            _playedText.Position = new Vector2(GameEnvironment.Screen.X / 2 - 150, GameEnvironment.Screen.Y / 2 + 20);
            _playedText.Color = Color.White;
            _playedText.Text = "Matches played:";
            Add(_playedText);

            _backButton = new Button(new Vector2(GameEnvironment.Screen.X / 4 - 200, GameEnvironment.Screen.Y / 2 + 200), 1f, "MenuButton");
            _backButton.Text = "Go back";
            _backButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.TITLE_SCREEN);
            Add(_backButton);

            //DatabaseAPI.Instance.GetUserWins(GlobalSettingsManager.Username, OnGetWins);
        }

        public override void Reset()
        {
            base.Reset();
            // Reset any state or variables if needed
            _usernameText.Text = "Username: " + Name;

            DatabaseAPI.Instance.GetUserWins(Name, OnGetWins);
            _winText.Text = "Wins:" + _wins;

            DatabaseAPI.Instance.GetUserLosses(Name, OnGetLosses);
            _lossText.Text = "Losses:" + _losses;

            DatabaseAPI.Instance.GetUserMatchesPlayed(Name, OnGetPlayed);
            _playedText.Text = "Matches Played:" + _played;
        }

        private void OnGetWins(GetWin wins)
        {
            _wins = wins.WinCount;
            Console.Write("Wins work");
        }

        private void OnGetLosses(GetLoss losses)
        {
            _losses = losses.LossCount;
            Console.Write("Losses work");
        }

        private void OnGetPlayed(GetMatchesPlayed played)
        {
            _played = played.MatchesPlayedCount;
            Console.Write("Matches work");
        }
	}
}
