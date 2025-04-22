using Microsoft.Xna.Framework;
using Blok3Game.Engine.UI;
using Blok3Game.Engine.GameObjects;
using Microsoft.Xna.Framework.Graphics;
using Blok3Game.Engine.Helpers;

namespace Blok3Game.GameStates
{
    public class TitleScreen : MovableMenuItem
    {
        // plaats hier variabelen

        private Button startButton;
        private Button loginButton;
        private Button exitButton;
        private SpriteGameObject customBackground;
        public TitleScreen() : base()
        {
            // constructor

            customBackground = new SpriteGameObject("Images/UI/TitleScreen", 0, "background");
            customBackground.Scale = 1f;
            customBackground.Position = new Vector2(0, 0);
            Add(customBackground);

            startButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 50, GameEnvironment.Screen.Y / 2 + 50), 0.35f, "MenuButton");
            startButton.Text = "Find Room";
            startButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo("LEVEL");
            Add(startButton);

            loginButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 50, GameEnvironment.Screen.Y / 2 + 100), 0.35f, "MenuButton");
            loginButton.Text = "Login";
            loginButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo("LOGIN");
            Add(loginButton);

            exitButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 50, GameEnvironment.Screen.Y / 2 + 150), 0.35f, "MenuButton");
            exitButton.Text = "Exit";
            exitButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo("EXIT");
            Add(exitButton);
        }

        public override void Reset()
        {
            base.Reset();
            Animate(AnimationState.MovingInscreenInactive);
        }
    }
}
