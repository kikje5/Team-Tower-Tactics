using Microsoft.Xna.Framework;
using Blok3Game.Engine.UI;
using Blok3Game.Engine.GameObjects;
using System.Collections.Generic;
using Blok3Game.Units;


namespace Blok3Game.GameStates
{
    public class GameOverScreen : GameState
    {
        private Button _rematchButton;
        private Button _goToTitleScreen;
        private SpriteGameObject _customBackground;

        public GameOverScreen() : base()
        {
            // Add background images
            _customBackground = new SpriteGameObject("Images/UI/GameOverScreenTitle", 0, "Background");
            _customBackground.Scale = 0.4f;
            Add(_customBackground);

            // Add rematch button, when clicked -> join room
            _rematchButton = new Button(new Vector2(420 , 320), 0.6f, "MenuButton");
            _rematchButton.Text = "Rematch";
            _rematchButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.GAME_STATE); // Or should this switch to unitselectionScreen, so both players can switch their strategy + teamcombination?
            Add(_rematchButton);

            // Add gototitlescreen Button, when clicked --> goes to titlescreen
            _goToTitleScreen = new Button(new Vector2(420 , 370), 0.6f, "MenuButton");
            _goToTitleScreen.Text = "Menu";
            _goToTitleScreen.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.TITLE_SCREEN);
            Add(_goToTitleScreen);
        }
    }
}
