using Microsoft.Xna.Framework;
using Blok3Game.Engine.UI;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.JSON;
using System;
using Blok3Game.Engine.Settings;
using Blok3Game.Engine;

namespace Blok3Game.GameStates
{
    public class LoginScreen : GameObjectList
    {
        // plaats hier variabelen

        private Button _submitButton;
        private Button _noAccountButton;
        private Button _backButton;
        private TextGameObject _usernameText;
        private TextGameObject _passwordText;

        private TextGameObject _createAccountText;
        private SpriteGameObject _background;

        private TextInput _usernameInput;
        private TextInput _passwordInput;

        private float _scale = 0.3f;

        public LoginScreen() : base()
        {
            // constructor

            _background = new SpriteGameObject("Images/UI/LoginScreenTitle");
            _background.Scale = _scale;
            _background.Position = new Vector2(100, 0);
            Add(_background);

            // input text at usernameBar
            _usernameInput = new TextInput(new Vector2(GameEnvironment.Screen.X / 2 - 150, GameEnvironment.Screen.Y / 2 - 50), 0.15f);
            Add(_usernameInput);

            // Add Label for usernameBar
            _usernameText = new TextGameObject("Fonts/SpriteFont", 1, "usernameLabel");
            _usernameText.Position = new Vector2(GameEnvironment.Screen.X / 2 - 150, GameEnvironment.Screen.Y / 2 - 70);
            _usernameText.Color = Color.White;
            _usernameText.Text = "Username";
            Add(_usernameText);

            _backButton = new Button(new Vector2(GameEnvironment.Screen.X / 4 - 200, GameEnvironment.Screen.Y / 2 + 200), 0.4f, "MenuButton");
            _backButton.Text = "Go back";
            _backButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.TITLE_SCREEN);
            Add(_backButton);

            // input text at passwordBar
            _passwordInput = new TextInput(new Vector2(GameEnvironment.Screen.X / 2 - 150, GameEnvironment.Screen.Y / 2 + 50), 0.15f);
            Add(_passwordInput);

            _passwordText = new TextGameObject("Fonts/SpriteFont", 1, "passwordLabel");
            _passwordText.Position = new Vector2(GameEnvironment.Screen.X / 2 - 150, GameEnvironment.Screen.Y / 2 + 30);
            _passwordText.Color = Color.White;
            _passwordText.Text = "Password";
            Add(_passwordText);

            _submitButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 50, GameEnvironment.Screen.Y / 2 + 125), 0.4f, "MenuButton");
            _submitButton.Text = "Submit";
            _submitButton.Clicked += (sender) =>
            {
                string username = _usernameInput.Text;
                string password = _passwordInput.Text;
                Console.WriteLine("Username: " + username);
                Console.WriteLine("Password: " + password);
                if (username.Length < 3 || username.Length > 20)
                {
                    Console.WriteLine("Username must be between 3 and 20 characters.");
                    return;
                }

                if (password.Length < 6 || password.Length > 127)
                {
                    Console.WriteLine("Password must be between 6 and 127 characters.");
                    return;
                }
                DatabaseAPI.Instance.LoginToUser(username, password, OnLogin);
            };
            Add(_submitButton);

            _noAccountButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 50, GameEnvironment.Screen.Y / 2 + 200), 0.4f, "MenuButton");
            _noAccountButton.Text = "Signup";
            _noAccountButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.SIGNUP);
            Add(_noAccountButton);

            _createAccountText = new TextGameObject("Fonts/SpriteFont", 1, "passwordLabel");
            _createAccountText.Position = new Vector2(GameEnvironment.Screen.X / 2 - 50, GameEnvironment.Screen.Y / 2 + 170);
            _createAccountText.Color = Color.White;
            _createAccountText.Text = "No    account?";
            Add(_createAccountText);

        }

        private void OnLogin(LoginToUser response)
        {
            if (response.LoginWasSuccessful)
            {
                GlobalSettingsManager.Username = response.Name;
                GameEnvironment.GameStateManager.SwitchTo(GameStateManager.TITLE_SCREEN);
            }
            else
            {
                // Handle login failure (e.g., show an error message)
                Console.WriteLine("Login failed: " + response.Name + " " + response.PasswordDigest);
            }
        }
    }
}
