using Microsoft.Xna.Framework;
using Blok3Game.Engine.UI;
using Blok3Game.Engine.GameObjects;
using Microsoft.Xna.Framework.Graphics;
using Blok3Game.Engine.Helpers;
using Blok3Game.Engine;
using Blok3Game.Engine.JSON;
using System;
using Blok3Game.Engine.Settings;

namespace Blok3Game.GameStates
{
    public class SignUpScreen : GameObjectList
    {
        private Button _submitButton;
        private Button _backButton;
        private TextGameObject _usernameText;
        private TextGameObject _passwordText;
        private SpriteGameObject _customBackground;

        private TextInput _usernameInput;
        private TextInput _passwordInput;
        public SignUpScreen() : base()
        {

            // Add BackgroundTitle to screen
            _customBackground = new SpriteGameObject("Images/UI/SignupScreenTitle");
            _customBackground.Scale = 0.3f;
            _customBackground.Position = new Vector2(100, 0);
            Add(_customBackground);

            // input text at usernameBar
            _usernameInput = new TextInput(new Vector2(GameEnvironment.Screen.X / 2 - 150, GameEnvironment.Screen.Y / 2 - 50), 0.15f);
            Add(_usernameInput);

            // Add Label for usernameBar
            _usernameText = new TextGameObject("Fonts/SpriteFont", 1, "usernameLabel");
            _usernameText.Position = new Vector2(GameEnvironment.Screen.X / 2 - 150, GameEnvironment.Screen.Y / 2 - 70);
            _usernameText.Color = Color.White;
            _usernameText.Text = "Username";
            Add(_usernameText);

            // input text at passwordBar
            _passwordInput = new TextInput(new Vector2(GameEnvironment.Screen.X / 2 - 150, GameEnvironment.Screen.Y / 2 + 50), 0.15f);
            Add(_passwordInput);

            // Add Label for passwordBar
            _passwordText = new TextGameObject("Fonts/SpriteFont", 1, "passwordLabel");
            _passwordText.Position = new Vector2(GameEnvironment.Screen.X / 2 - 150, GameEnvironment.Screen.Y / 2 + 30);
            _passwordText.Color = Color.White;
            _passwordText.Text = "Password";
            Add(_passwordText);

            // Add submit Button to go back to TitleScreen
            _submitButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 50, GameEnvironment.Screen.Y / 2 + 125), 0.35f, "MenuButton");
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
                DatabaseAPI.Instance.CreateUser(username, password, OnCreateUser);
            };
            Add(_submitButton);

            // Button goes to previous screen
            _backButton = new Button(new Vector2(70, 450), 0.4f, "MenuButton");
            _backButton.Text = "Go back";
            _backButton.Clicked += (sender) =>
            GameEnvironment.GameStateManager.SwitchTo(GameStateManager.GO_TO_PREVIOUS_SCREEN);
            Add(_backButton);

        }
        private void OnCreateUser(CreateUser response)
        {
            if (response.UserWasCreated)
            {
                GlobalSettingsManager.Username = response.Name;
                GameEnvironment.GameStateManager.SwitchTo(GameStateManager.TITLE_SCREEN);
            }
            else
            {
                // Handle error, e.g., show a message to the user
                Console.WriteLine("Error", "User could not be created. Please try again.");
            }
        }
    }
}
