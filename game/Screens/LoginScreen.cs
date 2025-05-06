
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
        public LoginScreen() : base()
        {
            // constructor

            loginButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 50, GameEnvironment.Screen.Y / 2 + 100), 0.35f, "MenuButton");
            loginButton.Text = "SignUp";
            loginButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.TITLE_SCREEN);
            Add(loginButton);



        }
    }
}
