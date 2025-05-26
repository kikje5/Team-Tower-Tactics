using Microsoft.Xna.Framework;
using Blok3Game.Engine.UI;
using Blok3Game.Engine.GameObjects;
using Microsoft.Xna.Framework.Graphics;
using Blok3Game.Engine.Helpers;
using Blok3Game.Engine;
using System;
using Blok3Game.Engine.JSON;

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
        private SpriteGameObject _customBackground;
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
            // startButton.Text = "Start game";
            // startButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.GAME_STATE);
            Add(_startButton);

            // signUpButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 50, GameEnvironment.Screen.Y / 2 + 100), 0.4f, "MenuButton");
            // signUpButton.Text = "SignUp";
            // signUpButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.SIGNUP);
            // Add(signUpButton);


            _loginButton = new Button(new Vector2(0, 0), 0.6f, "MenuButton");
            _loginButton.Text = "Login";
            _loginButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.LOGIN);
            Add(_loginButton);


            _settingsButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 75, GameEnvironment.Screen.Y / 2 + 100), 0.6f, "MenuButton");
            _settingsButton.Text = "Settings";
            _settingsButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.SETTINGS_SCREEN);
            Add(_settingsButton);

            _exitButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 75, GameEnvironment.Screen.Y / 2 + 150), 0.6f, "MenuButton");
            _exitButton.Text = "Exit";
            _exitButton.Clicked += (sender) => GameEnvironment.instance.Exit();
            Add(_exitButton);

            Button testDatabaseButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 75, GameEnvironment.Screen.Y / 2 + 200), 0.6f, "MenuButton");
            testDatabaseButton.Text = "Test Database";
            testDatabaseButton.Clicked += (sender) => testDatabase();
            Add(testDatabaseButton);

        }

        public override void Reset()
        {
            base.Reset();
            // Animate(AnimationState.MovingInscreenInactive);
        }

        private void testDatabase()
        {
            string name = "test";
            name += Random.Shared.Next(0, 100).ToString();
            string password = "test";
            password += Random.Shared.Next(0, 100).ToString();
            DatabaseAPI.Instance.CreateUser(name, password, (CreateUser result) => { Console.WriteLine(result.UserWasCreated); });
            System.Threading.Thread.Sleep(1000);
            DatabaseAPI.Instance.LoginToUser(name, password, (LoginToUser result) => { Console.WriteLine(result.LoginWasSuccessful); });
            System.Threading.Thread.Sleep(1000);
            DatabaseAPI.Instance.DeleteUser(name, password, (DeleteUser result) => { Console.WriteLine(result.UserWasDeleted); });
        }
    }
}
