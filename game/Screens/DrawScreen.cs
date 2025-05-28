using Microsoft.Xna.Framework;
using Blok3Game.Engine.UI;
using Blok3Game.Engine.GameObjects;
using System.Collections.Generic;
using Blok3Game.Units;


namespace Blok3Game.GameStates
{
    public class DrawScreen : GameState
    {
        private Button _rematchButton;
        private Button _goToTitleScreen;
        private SpriteGameObject _customBackground;

        public DrawScreen() : base()
        {
            // Add background images
            _customBackground = new SpriteGameObject("Images/UI/DrawScreen", 0, "Background");
            _customBackground.Scale = 0.4f;
            Add(_customBackground);

            // Add rematch button, when clicked -> join room
            _rematchButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 60, GameEnvironment.Screen.Y / 2 + 50), 0.6f, "MenuButton");
            _rematchButton.Text = "Rematch";
            _rematchButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.UNIT_SELECT_STATE);
            Add(_rematchButton);

            // Add gototitlescreen Button, when clicked --> goes to titlescreen
            _goToTitleScreen = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 60, GameEnvironment.Screen.Y / 2 + 100), 0.6f, "MenuButton");
            _goToTitleScreen.Text = "Menu";
            _goToTitleScreen.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.TITLE_SCREEN);
            Add(_goToTitleScreen);
        }
    }
}
