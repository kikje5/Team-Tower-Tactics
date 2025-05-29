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

		private Button _logOutButton;

		public AccountScreen() : base()
		{
			// Add Label for usernameBar
			_usernameText = new TextGameObject("Fonts/SpriteFont", 1, "usernameLabel");
			_usernameText.Position = new Vector2(GameEnvironment.Screen.X / 2 - 150, GameEnvironment.Screen.Y / 2 - 70);
			_usernameText.Color = Color.White;
			_usernameText.Text = "Username";
			Add(_usernameText);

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
		}

		public override void Reset()
		{
			base.Reset();
			// Reset any state or variables if needed
			_usernameText.Text = "Username: " + GlobalSettingsManager.Username;
		}
	}
}
