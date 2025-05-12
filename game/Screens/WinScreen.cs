using Microsoft.Xna.Framework;
using Blok3Game.Engine.UI;
using Blok3Game.Engine.GameObjects;
using System.Collections.Generic;
using Blok3Game.Units;


namespace Blok3Game.GameStates
{
    public class WinScreen : GameObjectList
    {
        public List<UnitType> UnitsList = new List<UnitType>();
        private Button _rematchButton;
        private Button _goToTitleScreen;
        private SpriteGameObject _customBackground;

        public WinScreen() : base()
        {
            // Add background images
            _customBackground = new SpriteGameObject("Images/UI/WinScreenTitle", 0, "Background");
            Add(_customBackground);

            // Add rematch button, when clicked -> join room
            _rematchButton = new Button(new Vector2(400 , 600), 0.4f, "MenuButton");
            _rematchButton.Text = "Rematch";
            _rematchButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.LOBBY_JOIN_OR_CREATE_STATE);
            Add(_rematchButton);

            // Add gototitlescreen Button, when clicked --> goes to titlescreen
            _goToTitleScreen = new Button(new Vector2(400 , 700), 0.4f, "MenuButton");
            _goToTitleScreen.Text = "Menu";
            _goToTitleScreen.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.TITLE_SCREEN);
            Add(_goToTitleScreen);
        }
    }
}
