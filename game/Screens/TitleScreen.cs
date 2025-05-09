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
            // startButton.Text = "Find Room";
            // startButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.LOBBY_JOIN_OR_CREATE_STATE);
            _startButton.Text = "Start game";
            _startButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.GAME_STATE);
            Add(_startButton);

            // signUpButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 50, GameEnvironment.Screen.Y / 2 + 100), 0.4f, "MenuButton");
            // signUpButton.Text = "SignUp";
            // signUpButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.SIGNUP);
            // Add(signUpButton);


            _loginButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 75, GameEnvironment.Screen.Y / 2 + 100), 0.6f, "MenuButton");
            _loginButton.Text = "Login";
            _loginButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.LOGIN);
            Add(_loginButton);

            _exitButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 75, GameEnvironment.Screen.Y / 2 + 150), 0.6f, "MenuButton");
            _exitButton.Text = "Exit";
            _exitButton.Clicked += (sender) => GameEnvironment.instance.Exit();
            Add(_exitButton);


        }

        public override void Reset()
        {
            //DatabaseAPI.CreateUser("test", "test", (CreateUser result) => { Console.WriteLine(result.UserWasCreated); });
            //DatabaseAPI.LoginToUser("test", "test", (LoginToUser result) => { Console.WriteLine(result.LoginWasSuccessful); });
            //DatabaseAPI.DeleteUser("test", "test", (DeleteUser result) => { Console.WriteLine(result.UserWasDeleted); });
            base.Reset();
            // Animate(AnimationState.MovingInscreenInactive);
        }
    }
}
