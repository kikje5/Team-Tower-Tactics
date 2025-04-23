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
        public SignUpScreen() : base()
        {

            signUpButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 50, GameEnvironment.Screen.Y / 2 + 100), 0.35f, "MenuButton");
            signUpButton.Text = "SignUp";
            signUpButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo("TITLE_SCREEN");
            Add(signUpButton);

        }
    }
}
            // constructor
