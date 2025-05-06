using Microsoft.Xna.Framework;
using Blok3Game.Engine.UI;
using Blok3Game.Engine.GameObjects;
using Microsoft.Xna.Framework.Graphics;
using Blok3Game.Engine.Helpers;

namespace Blok3Game.GameStates
{
    public class TitleScreen : GameObjectList
    {
        // plaats hier variabelen

        private Button startButton;
        private Button signUpButton;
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

            startButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 75, GameEnvironment.Screen.Y / 2 + 50), 0.6f, "MenuButton");
            // startButton.Text = "Find Room";
            // startButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.LOBBY_JOIN_OR_CREATE_STATE);
            startButton.Text = "Start game";
            startButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.GAME_STATE);
            Add(startButton);

            // signUpButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 50, GameEnvironment.Screen.Y / 2 + 100), 0.4f, "MenuButton");
            // signUpButton.Text = "SignUp";
            // signUpButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.SIGNUP);
            // Add(signUpButton);


            loginButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 75, GameEnvironment.Screen.Y / 2 + 100), 0.6f, "MenuButton");
            loginButton.Text = "Login";
            loginButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.LOGIN);
            Add(loginButton);

            exitButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 75, GameEnvironment.Screen.Y / 2 + 150), 0.6f, "MenuButton");
            exitButton.Text = "Exit";
            exitButton.Clicked += (sender) => GameEnvironment.instance.Exit();
            Add(exitButton);
        }

        public override void Reset()
        {
            base.Reset();
            // Animate(AnimationState.MovingInscreenInactive);
        }
    }
}
