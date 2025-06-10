using System;
using Blok3Game.Engine.AssetHandler;
using Blok3Game.Engine.JSON;
using Blok3Game.Engine.SocketIOClient;
using Blok3Game.GameStates;
using Blok3Game.Units;
using System.Collections.Generic;
using Blok3Game.Board;
using Microsoft.Xna.Framework;
using Blok3Game.Engine.GameObjects;

namespace BaseProject
{
    public class Game : GameEnvironment
    {
        private TeamColor _teamColor;
        private GameBoard _gameBoard;
        private BoardState _boardState;
        private List<UnitType> selectedUnits;

        protected override void LoadContent()
        {
            base.LoadContent();

            screen = new Point(960, 540);
            ApplyResolutionSettings(false, true);

            selectedUnits = new List<UnitType>();
            _boardState = new BoardState();
            _gameBoard = new GameBoard(_boardState);

            //AssetManager.AudioManager.PlaySong("main_menu", true);

            GameStateManager.AddGameState(GameStateManager.LOBBY_JOIN_OR_CREATE_STATE, new LobbyJoinOrCreateState());
            GameStateManager.AddGameState(GameStateManager.LOBBY_CREATE_GAME_STATE, new LobbyCreateGameState());
            GameStateManager.AddGameState(GameStateManager.LOBBY_JOIN_GAME_STATE, new LobbyJoinGameState());
            GameStateManager.AddGameState(GameStateManager.LOBBY_WAIT_FOR_PLAYERS_STATE, new LobbyWaitForPlayersState());
            GameStateManager.AddGameState(GameStateManager.UNIT_SELECT_STATE, new UnitSelectionState(_gameBoard, _teamColor, _boardState));
            GameStateManager.AddGameState(GameStateManager.UNIT_PLACE_STATE, new UnitPlacementState(_gameBoard, _teamColor, selectedUnits, _boardState));
            GameStateManager.AddGameState(GameStateManager.GAME_STATE, new GameState());

            GameStateManager.AddGameState(GameStateManager.TITLE_SCREEN, new TitleScreen());
            GameStateManager.AddGameState(GameStateManager.LOGIN, new LoginScreen());
            GameStateManager.AddGameState(GameStateManager.SIGNUP, new SignUpScreen());
            GameStateManager.AddGameState(GameStateManager.ACCOUNT_SCREEN, new AccountScreen());
            GameStateManager.AddGameState(GameStateManager.SEARCHED_ACCOUNT_STATS_SCREEN, new SearchedAccountStatsscreen());
            GameStateManager.AddGameState(GameStateManager.SEARCH_ACCOUNT_SCREEN, new SearchAccountScreen());

            GameStateManager.AddGameState(GameStateManager.WIN_SCREEN, new WinScreen());
            GameStateManager.AddGameState(GameStateManager.DRAW_SCREEN, new DrawScreen());

            GameStateManager.AddGameState(GameStateManager.GAMEOVER_SCREEN, new GameOverScreen());

            GameStateManager.AddGameState(GameStateManager.SETTINGS_SCREEN, new SettingsScreen());



            GameStateManager.SwitchTo(GameStateManager.TITLE_SCREEN);

            //GameStateManager.SwitchTo(GameStateManager.GAME_STATE);


            // GameStateManager.SwitchTo(GameStateManager.LOBBY_JOIN_OR_CREATE_STATE);

        }

        protected override void OnExiting(object sender, EventArgs args)
        {
            base.OnExiting(sender, args);

            SocketClient.Instance.SendDataPacket(new LeaveRoomData());
        }
    }
}
