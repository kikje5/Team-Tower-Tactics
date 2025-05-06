
using Microsoft.Xna.Framework;
using Blok3Game.Engine.UI;
using Blok3Game.Engine.GameObjects;
using Microsoft.Xna.Framework.Graphics;
using Blok3Game.Engine.Helpers;

namespace Blok3Game.GameStates
{
    public class LoginScreen : GameObjectList
    {
        // plaats hier variabelen

        private Button submitButton;
        private Button noAccountButton;
        private Button backButton;
        private TextGameObject usernameText;
        private TextGameObject passwordText;

        private TextGameObject createAccountText;
        private SpriteGameObject background;

        private TextInput usernameInput;
        private TextInput passwordInput;

        private float Scale = 0.3f;

        public LoginScreen() : base()
        {
            // constructor

            background = new SpriteGameObject("Images/UI/LoginScreenTitle");
            background.Scale = Scale;
            background.Position = new Vector2(100, 0);
            Add(background);

            // input text at usernameBar
            usernameInput = new TextInput(new Vector2(GameEnvironment.Screen.X / 2 - 150, GameEnvironment.Screen.Y / 2 + 50), 0.15f);
            Add(usernameInput);

            // Add Label for usernameBar
            usernameText = new TextGameObject("Fonts/SpriteFont", 1, "usernameLabel");
            usernameText.Position = new Vector2(GameEnvironment.Screen.X / 2 - 150, GameEnvironment.Screen.Y / 2 - 70);
            usernameText.Color = Color.White;
            usernameText.Text = "Username";
            Add(usernameText);

            backButton = new Button(new Vector2(GameEnvironment.Screen.X / 4 - 200, GameEnvironment.Screen.Y / 2 + 200), 0.4f, "MenuButton");
            backButton.Text = "Go back";
            backButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.TITLE_SCREEN);
            Add(backButton);

            // input text at passwordBar
            passwordInput = new TextInput(new Vector2(GameEnvironment.Screen.X / 2 - 150, GameEnvironment.Screen.Y / 2 - 50), 0.15f);
            Add(passwordInput);

            passwordText = new TextGameObject("Fonts/SpriteFont", 1, "passwordLabel");
            passwordText.Position = new Vector2(GameEnvironment.Screen.X / 2 - 150, GameEnvironment.Screen.Y / 2 + 30);
            passwordText.Color = Color.White;
            passwordText.Text = "Password";
            Add(passwordText);

            submitButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 50, GameEnvironment.Screen.Y / 2 + 125), 0.4f, "MenuButton");
            submitButton.Text = "Submit";
            submitButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.TITLE_SCREEN);
            Add(submitButton);

            noAccountButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 50, GameEnvironment.Screen.Y / 2 + 200), 0.4f, "MenuButton");
            noAccountButton.Text = "Signup";
            noAccountButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.SIGNUP);
            Add(noAccountButton);

            createAccountText = new TextGameObject("Fonts/SpriteFont", 1, "passwordLabel");
            createAccountText.Position = new Vector2(GameEnvironment.Screen.X / 2 - 50, GameEnvironment.Screen.Y / 2 + 170);
            createAccountText.Color = Color.White;
            createAccountText.Text = "No    account?";
            Add(createAccountText);

        }
    }
}
