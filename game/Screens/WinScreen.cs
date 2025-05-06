using Microsoft.Xna.Framework;
using Blok3Game.Engine.UI;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.Helpers;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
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

            // Add rematch button, when clicked -> join room.
            _rematchButton = new Button(new Vector2(400 , 600), 0.4f, "MenuButton");
            _rematchButton.Text = "Rematch";
            _rematchButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.LOBBY_JOIN_OR_CREATE_STATE);


            _goToTitleScreen = new Button(new Vector2(400 , 700), 0.4f, "MenuButton");
            _goToTitleScreen.Text = "Menu";
            _goToTitleScreen.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.TITLE_SCREEN);

        }
    }
}
