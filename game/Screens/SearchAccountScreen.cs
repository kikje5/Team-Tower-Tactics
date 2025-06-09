using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.UI;
using Microsoft.Xna.Framework;

namespace Blok3Game.GameStates
{
    public class SearchAccountScreen : GameObjectList
    {
        private TextInput _usernameInput;
        public SearchAccountScreen() : base()
        {
            _usernameInput = new TextInput(new Vector2(GameEnvironment.Screen.X / 2 - 150, GameEnvironment.Screen.Y / 2 - 50), 0.15f);
            Add(_usernameInput);
        }

    }
}
