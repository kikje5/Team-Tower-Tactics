using Microsoft.Xna.Framework;
using Blok3Game.Engine.UI;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.Helpers;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;


namespace Blok3Game.GameStates
{
    public class WinScreen : GameObjectList
    {

        private Button rematchButton;
        private Button goToTitleScreen;

        public WinScreen() : base()
        {


            rematchButton = new Button(new Vector2(400 , 0), 0.4f, "MenuButton");
            rematchButton.Text = "Rematch";
            rematchButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.LOBBY_JOIN_OR_CREATE_STATE);



        }
    }
}
