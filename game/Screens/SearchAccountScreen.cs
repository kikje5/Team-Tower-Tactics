using System;
using Blok3Game.Engine;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.JSON;
using Blok3Game.Engine.UI;
using Microsoft.Xna.Framework;

namespace Blok3Game.GameStates
{
    public class SearchAccountScreen : GameObjectList
    {
        private TextInput _usernameInput;
        private Button _searchButton;
        public SearchAccountScreen() : base()
        {
            _usernameInput = new TextInput(new Vector2(GameEnvironment.Screen.X / 2 - 150, GameEnvironment.Screen.Y / 2 - 50), 0.15f);
            Add(_usernameInput);

            _searchButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 50, GameEnvironment.Screen.Y / 2 + 125), 0.4f, "MenuButton");
            _searchButton.Text = "Search";
            _searchButton.Clicked += (sender) =>
            {
                string username = _usernameInput.Text;
                if (username.Length < 3 || username.Length > 20)
                {
                    Console.WriteLine("Username must be between 3 and 20 characters.");
                    return;
                }
                DatabaseAPI.Instance.SearchUser(username, OnSearchUser);
            };
            Add(_searchButton);
        }

        private void OnSearchUser(SearchUser searchUser)
        {
            Console.WriteLine("IT SHOULD SWITHC SCREEN");
            if (searchUser.SearchWasSuccessful)
            {
                var Stats = (SearchedAccountScreen)GameEnvironment.GameStateManager.GetGameState(GameStateManager.SEARCHED_ACCOUNT_SCREEN);
                Stats.Name = searchUser.Name;
                Console.Write("THE NAME IS:" + searchUser.Name);
                //Stats.Reset();
                GameEnvironment.GameStateManager.SwitchTo(GameStateManager.SEARCHED_ACCOUNT_SCREEN);
            }
            else
            {
                Console.WriteLine("search failed, user does not exist");
            }
        }
    }
}
