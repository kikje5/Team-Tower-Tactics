using Microsoft.Xna.Framework;
using Blok3Game.Engine.UI;
using Blok3Game.Engine.GameObjects;
using Microsoft.Xna.Framework.Graphics;
using Blok3Game.Engine.Helpers;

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
            _customBackground = new SpriteGameObject("Images/UI/SignupScreenTitle");
            _customBackground.Scale = 0.3f;
            _customBackground.Position = new Vector2(100, 0);
            Add(_customBackground);

            // input text at usernameBar
            _usernameInput = new TextInput(new Vector2(GameEnvironment.Screen.X / 2 - 150, GameEnvironment.Screen.Y / 2 + 50), 0.15f);
            Add(_usernameInput);

            // Add Label for usernameBar
            _usernameText = new TextGameObject("Fonts/SpriteFont", 1, "usernameLabel");
            _usernameText.Position = new Vector2(GameEnvironment.Screen.X / 2 - 150, GameEnvironment.Screen.Y / 2 - 70);
            _usernameText.Color = Color.White;
            _usernameText.Text = "Username";
            Add(_usernameText);

            // input text at passwordBar
            _passwordInput = new TextInput(new Vector2(GameEnvironment.Screen.X / 2 - 150, GameEnvironment.Screen.Y / 2 - 50), 0.15f);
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
            // moet ik dit naar de login screen sturen, zodat je dan inlogt en vervolgens naar de titlescreen gaat?
            _submitButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.TITLE_SCREEN);
            Add(_submitButton);

            // Button to go to previous screen
            _backButton = new Button(new Vector2(70, 450), 0.4f, "MenuButton");
            _backButton.Text = "Go back";
            _backButton.Clicked += (sender) =>
            GameEnvironment.GameStateManager.SwitchTo(GameStateManager.GO_TO_PREVIOUS_SCREEN);
            Add(_backButton);

            // textGameObject = new TextGameObject("Fonts/SpriteFont", 1, "text");
            // textGameObject.Text = "";
            // textGameObject.Position = new Vector2(GameEnvironment.Screen.X / 2 - 100, GameEnvironment.Screen.Y / 2);
            // Add(textGameObject);

        }
        public override void HandleInput(InputHelper inputHelper)
        {
            base.HandleInput(inputHelper);

        }
    }
}

//             foreach (var input in textInputs)
//             {
//                 input.HandleInput(inputHelper);
//             }
//         }
//     }
// }

// username = new SpriteGameObject("Images/UI/TextInput@1x2", 0, "username");
// username.Scale = Scale;
// username.Position = new Vector2(GameEnvironment.Screen.X / 2 - 100, GameEnvironment.Screen.Y / 2);
// Add(username);


// password = new SpriteGameObject("Images/UI/TextInput@1x2", 0, "password");
// password.Scale = Scale;
// password.Position = new Vector2(GameEnvironment.Screen.X / 2 - 100, GameEnvironment.Screen.Y / 2 - 200);
// Add(password);
