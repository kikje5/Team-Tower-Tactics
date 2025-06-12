using Microsoft.Xna.Framework;
using Blok3Game.Engine.UI;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.Settings;
using System;

namespace Blok3Game.GameStates
{
    public class TitleScreen : GameObjectList
    {
        // plaats hier variabelen

        private Button _startButton;
        // private Button signUpButton;
        private Button _loginButton;
        private Button _settingsButton;
        private Button _exitButton;
        private Button _searchUserButton;
        private SpriteGameObject _customBackground;
        private bool loggedIn;
        public TitleScreen() : base()
        {
            // constructor

            _customBackground = new SpriteGameObject("Images/UI/TitleScreen", 0, "background");
            _customBackground.Scale = 1f;
            _customBackground.Position = new Vector2(0, 0);
            Add(_customBackground);

            _startButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 75, GameEnvironment.Screen.Y / 2 + 50), 0.6f, "MenuButton");
            _startButton.Text = "Find Room";
            _startButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.LOBBY_JOIN_OR_CREATE_STATE);
            // _startButton.Text = "Start game";
            // _startButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.UNIT_SELECT_STATE);
            Add(_startButton);

            // signUpButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 50, GameEnvironment.Screen.Y / 2 + 100), 0.4f, "MenuButton");
            // signUpButton.Text = "SignUp";
            // signUpButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.SIGNUP);
            // Add(signUpButton);


            _loginButton = new Button(new Vector2(0, 0), 0.6f, "MenuButton");
            _loginButton.Text = "Login";
            _loginButton.Clicked += (sender) => LoginButton();
            Add(_loginButton);

            _searchUserButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 75, GameEnvironment.Screen.Y / 2 + 200), 0.6f, "MenuButton");
            _searchUserButton.Text = "Search user";
            _searchUserButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.SEARCH_ACCOUNT_SCREEN);
            Add(_searchUserButton);


            _settingsButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 75, GameEnvironment.Screen.Y / 2 + 100), 0.6f, "MenuButton");
            _settingsButton.Text = "Settings";
            _settingsButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.SETTINGS_SCREEN);
            Add(_settingsButton);

            _exitButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 75, GameEnvironment.Screen.Y / 2 + 150), 0.6f, "MenuButton");
            _exitButton.Text = "Exit";
            _exitButton.Clicked += (sender) => GameEnvironment.instance.Exit();
            Add(_exitButton);

        }

        public override void Reset()
        {
            base.Reset();
            string username = GlobalSettingsManager.Username;
            var Stats = (AccountScreen)GameEnvironment.GameStateManager.GetGameState(GameStateManager.ACCOUNT_SCREEN);
            Stats.Name = username;
            if (string.IsNullOrEmpty(username)) //SO THIS IS CAUSING THE BUG, THE BUTTON THING
            {
                _loginButton.Text = "Login";
                loggedIn = false;
            }
            else
            {
                _loginButton.Text = username;
                loggedIn = true;
            }
            // Animate(AnimationState.MovingInscreenInactive);
        }

        private void LoginButton()
        {
            if (!loggedIn)
            {
                GameEnvironment.GameStateManager.SwitchTo(GameStateManager.LOGIN);
            }
            else
            {
                GameEnvironment.GameStateManager.SwitchTo(GameStateManager.ACCOUNT_SCREEN);
            }
        }
    }
}
