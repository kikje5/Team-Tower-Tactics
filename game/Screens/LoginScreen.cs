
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

        private Button backButton;
        private TextGameObject usernameText;
        private TextGameObject passwordText;

        private SpriteGameObject background;
        private float Scale = 0.3f;

        private TextInput usernameInput;
        private TextInput passwordInput;

        public LoginScreen() : base()
        {
            // constructor

            background = new SpriteGameObject ("Images/UI/LoginScreenTitle");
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

            submitButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 50, GameEnvironment.Screen.Y / 2 + 150), 0.4f, "MenuButton");
            submitButton.Text = "Submit";
            submitButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.TITLE_SCREEN);
            Add(submitButton);

            backButton = new Button(new Vector2(GameEnvironment.Screen.X / 4 - 200, GameEnvironment.Screen.Y / 2 + 200), 0.4f, "MenuButton");
            backButton.Text = "Go back";
            backButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.TITLE_SCREEN);
            Add(backButton);


            // background = new SpriteGameObject("Images/UI/TextInput@1x2", 0, "background");
            // background.Scale = Scale;
            // background.Position = new Vector2(GameEnvironment.Screen.X / 2 - 100, GameEnvironment.Screen.Y / 2);
            // Add(background);

            // input text at passwordBar
            passwordInput = new TextInput(new Vector2(GameEnvironment.Screen.X / 2 - 150, GameEnvironment.Screen.Y / 2 - 50), 0.15f);
            Add(passwordInput);

            passwordText = new TextGameObject("Fonts/SpriteFont", 1, "passwordLabel");
            passwordText.Position = new Vector2(GameEnvironment.Screen.X / 2 - 150, GameEnvironment.Screen.Y / 2 + 30);
            passwordText.Color = Color.White;
            passwordText.Text = "Password";
            Add(passwordText);

        }
    }
}
