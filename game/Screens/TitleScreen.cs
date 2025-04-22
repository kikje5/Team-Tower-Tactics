using Microsoft.Xna.Framework;
using Blok3Game.Engine.UI;
using Blok3Game.Engine.GameObjects;
using Microsoft.Xna.Framework.Graphics;

namespace Blok3Game.GameStates
{
    public class TitleScreen : GameObjectList
    {
        // plaats hier variabelen

        private Button startButton;
        private Button loginButton;
        private Button exitButton;
        // private string playerName;
        // private TextInput nameInput;
        private static bool closeGame = false;
        private SpriteGameObject customBackground;
        public TitleScreen() : base()
        {
            // constructor

            startButton = new Button(new Vector2
            (GameEnvironment.Screen.X / 2 + 100,
            GameEnvironment.Screen.Y / 2 + 300), 0.35f, "Images/UI/MenuButton");
            startButton.Text = "Find Room";
            startButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo("LEVEL");
            Add(startButton);

            loginButton = new Button(new Vector2
            (GameEnvironment.Screen.X / 2 + 100,
            GameEnvironment.Screen.Y / 2 + 250), 0.35f, "Images/UI/MenuButton");
            loginButton.Text = "Login";
            loginButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo("LOGIN");
            Add(loginButton);

            exitButton = new Button(new Vector2
            (GameEnvironment.Screen.X / 2 + 100,
            GameEnvironment.Screen.Y / 2 + 200), 0.35f, "Images/UI/MenuButton");
            exitButton.Text = "Exit";
            exitButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo("EXIT");
            Add(exitButton);


        }

        public override void Reset()
        {
            base.Reset();

        }
    }
}
