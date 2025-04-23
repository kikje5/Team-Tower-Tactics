using Microsoft.Xna.Framework;
using Blok3Game.Engine.UI;
using Blok3Game.Engine.GameObjects;
using Microsoft.Xna.Framework.Graphics;
using Blok3Game.Engine.Helpers;

namespace Blok3Game.GameStates
{
    public class SignUpScreen : GameObjectList
    {
        // plaats hier variabelen

        private Button signUpButton;
        private TextGameObject textGameObject;
        private SpriteGameObject background;
        private float Scale = 0.1f;
        public SignUpScreen() : base()
        {

            signUpButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 50, GameEnvironment.Screen.Y / 2 + 100), 0.35f, "MenuButton");
            signUpButton.Text = "Submit";
            signUpButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.TITLE_SCREEN);
            Add(signUpButton);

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
