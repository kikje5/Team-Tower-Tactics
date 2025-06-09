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
	public class AccountScreen : GameObjectList
	{
		private Button _backButton;
		private TextGameObject _usernameText;
		private TextGameObject _winText;
		private TextGameObject _lossText;
		private TextGameObject _playedText;

		private Button _logOutButton;
		private int _wins = 0;
		private int _losses = 0;
		private int _played = 0;

		public AccountScreen() : base()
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

			_logOutButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 50, GameEnvironment.Screen.Y / 2 + 125), 1f, "MenuButton");
			_logOutButton.Text = "Log Out";
			_logOutButton.Clicked += (sender) =>
			{
				GlobalSettingsManager.Username = string.Empty;
				GameEnvironment.GameStateManager.SwitchTo(GameStateManager.TITLE_SCREEN);
			};
			Add(_logOutButton);

			//DatabaseAPI.Instance.GetUserWins(GlobalSettingsManager.Username, OnGetWins);
		}

		public override void Reset()
		{
			base.Reset();
			// Reset any state or variables if needed
			_usernameText.Text = "Username: " + GlobalSettingsManager.Username;

			_winText.Text = "Wins:" + _wins;
			DatabaseAPI.Instance.GetUserWins(GlobalSettingsManager.Username, OnGetWinss);

			_lossText.Text = "Losses:" + _losses;
			DatabaseAPI.Instance.GetUserLosses(GlobalSettingsManager.Username, OnGetLossess);

			_playedText.Text = "Matches Played:" + _played;
			DatabaseAPI.Instance.GetUserMatchesPlayed(GlobalSettingsManager.Username, OnGetPlayedd);
		}

		private void OnGetWinss(GetWin wins)
		{
			_wins = wins.WinCount;
			Console.Write("epic message here");
		}

		private void OnGetLossess(GetLoss losses)
		{
			_losses = losses.LossCount;
		}

		private void OnGetPlayedd(GetMatchesPlayed played)
		{
			_played = played.MatchesPlayedCount;
		}
	}
}
