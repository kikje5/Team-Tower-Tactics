using Microsoft.Xna.Framework;
using Blok3Game.Engine.UI;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.Helpers;
using System.Collections.Generic;

namespace Blok3Game.GameStates
{
    public class SignUpScreen : GameObjectList
    {
        // plaats hier variabelen

        private Button submitButton;
        private Button backButton;
        private TextGameObject usernameText;
        private TextGameObject passwordText;
        private SpriteGameObject customBackground;

        private TextInput usernameInput;
        private TextInput passwordInput;
        public SignUpScreen() : base()
        {
            customBackground = new SpriteGameObject ("Images/UI/SignupScreenTitle");
            customBackground.Scale = 0.3f;
            customBackground.Position = new Vector2(100, 0);
            Add(customBackground);

            // input text at usernameBar
            usernameInput = new TextInput(new Vector2(GameEnvironment.Screen.X / 2 - 150, GameEnvironment.Screen.Y / 2 + 50), 0.15f);
            Add(usernameInput);

            // Add Label for usernameBar
            usernameText = new TextGameObject("Fonts/SpriteFont", 1, "usernameLabel");
            usernameText.Position = new Vector2(GameEnvironment.Screen.X / 2 - 150, GameEnvironment.Screen.Y / 2 - 70);
            usernameText.Color = Color.White;
            usernameText.Text = "Username";
            Add(usernameText);

            // input text at passwordBar
            passwordInput = new TextInput(new Vector2(GameEnvironment.Screen.X / 2 - 150, GameEnvironment.Screen.Y / 2 - 50), 0.15f);
            Add(passwordInput);

            // Add Label for passwordBar
            passwordText = new TextGameObject("Fonts/SpriteFont", 1, "passwordLabel");
            passwordText.Position = new Vector2(GameEnvironment.Screen.X / 2 - 150, GameEnvironment.Screen.Y / 2 + 30);
            passwordText.Color = Color.White;
            passwordText.Text = "Password";
            Add(passwordText);

            // Add submit Button to go back to TitleScreen
            submitButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 50, GameEnvironment.Screen.Y / 2 + 125), 0.35f, "MenuButton");
            submitButton.Text = "Submit";
            // moet ik dit naar de login screen sturen, zodat je dan inlogt en vervolgens naar de titlescreen gaat?
            submitButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.TITLE_SCREEN);
            Add(submitButton);

            // Button to go to previous screen
            backButton = new Button(new Vector2(70, 450), 0.4f, "MenuButton");
            backButton.Text = "Go back";
            backButton.Clicked += (sender) =>
            GameEnvironment.GameStateManager.SwitchTo(GameStateManager.GO_TO_PREVIOUS_SCREEN);
            Add(backButton);

        }
        public override void HandleInput(InputHelper inputHelper)
        {
            base.HandleInput(inputHelper);
        }
    }
}
