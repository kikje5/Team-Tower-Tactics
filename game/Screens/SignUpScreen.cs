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

        private Button signUpButton;
        private Button backButton;
        protected List<TextInput> textInputs;
        protected List<TextGameObject> texts;
        private TextGameObject textGameObject;

        private TextInput usernameInput;
        private TextInput passwordInput;
        public SignUpScreen() : base()
        {

            textInputs = new List<TextInput>();
            texts = new List<TextGameObject>();

            // input text at usernameBar
            usernameInput = new TextInput(new Vector2(GameEnvironment.Screen.X / 2 - 150, GameEnvironment.Screen.Y / 2 + 50), 0.15f);
            Add(usernameInput);
            textInputs.Add(usernameInput);

            // Add Label for usernameBar
            textGameObject = new TextGameObject("Fonts/SpriteFont", 1, "text");
            textGameObject.Position = new Vector2(GameEnvironment.Screen.X / 2 - 150, GameEnvironment.Screen.Y / 2 + 30);
            textGameObject.Color = Color.White;
            textGameObject.Text = "Username";
            Add(textGameObject);

            // input text at passwordBar
            passwordInput = new TextInput(new Vector2(GameEnvironment.Screen.X / 2 - 150, GameEnvironment.Screen.Y / 2 - 50), 0.15f);
            Add(passwordInput);
            textInputs.Add(passwordInput);

            // Add Label for passwordBar
            textGameObject = new TextGameObject("Fonts/SpriteFont", 1, "text");
            textGameObject.Position = new Vector2(GameEnvironment.Screen.X / 2 - 150, GameEnvironment.Screen.Y / 2 - 70);
            textGameObject.Color = Color.White;
            textGameObject.Text = "Password";
            Add(textGameObject);

            // Add submit Button to go back to TitleScreen
            signUpButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 50, GameEnvironment.Screen.Y / 2 + 100), 0.35f, "MenuButton");
            signUpButton.Text = "Submit";
            signUpButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.TITLE_SCREEN);
            Add(signUpButton);

            backButton = new Button(new Vector2(GameEnvironment.Screen.X / 4 - 200, GameEnvironment.Screen.Y / 2 + 200), 0.4f, "MenuButton");
            backButton.Text = "Back";
            backButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.GO_TO_PREVIOUS_SCREEN);
            Add(backButton);

        }
        public override void HandleInput(InputHelper inputHelper){
            base.HandleInput(inputHelper);

            foreach (var input in textInputs){
                input.HandleInput(inputHelper);
            }
        }
    }
}

            // username = new SpriteGameObject("Images/UI/TextInput@1x2", 0, "username");
            // username.Scale = Scale;
            // username.Position = new Vector2(GameEnvironment.Screen.X / 2 - 100, GameEnvironment.Screen.Y / 2);
            // Add(username);


            // password = new SpriteGameObject("Images/UI/TextInput@1x2", 0, "password");
            // password.Scale = Scale;
            // password.Position = new Vector2(GameEnvironment.Screen.X / 2 - 100, GameEnvironment.Screen.Y / 2 - 200);
            // Add(password);
