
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
        private Button loginButton;
        private Button backButton;
        private TextGameObject textGameObject;
        private SpriteGameObject background;
        private float Scale = 0.1f;
        public LoginScreen() : base()
        {
            // constructor

            loginButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 50, GameEnvironment.Screen.Y / 2 + 150), 0.4f, "MenuButton");
            loginButton.Text = "Submit";
            loginButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.TITLE_SCREEN);
            Add(loginButton);

            backButton = new Button(new Vector2(GameEnvironment.Screen.X / 4 - 200, GameEnvironment.Screen.Y / 2 + 200), 0.4f, "MenuButton");
            backButton.Text = "Back";
            backButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.TITLE_SCREEN);
            Add(backButton);


            background = new SpriteGameObject("Images/UI/TextInput@1x2", 0, "background");
            background.Scale = Scale;
            background.Position = new Vector2(GameEnvironment.Screen.X / 2 - 100, GameEnvironment.Screen.Y / 2);
            Add(background);

            textGameObject = new TextGameObject("Fonts/SpriteFont", 1, "text");
            textGameObject.Text = "";
            textGameObject.Position = new Vector2(GameEnvironment.Screen.X / 2 - 100, GameEnvironment.Screen.Y / 2);
            Add(textGameObject);
        }
    }
}
