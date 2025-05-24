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
		private List<UnitType> selectedUnits;

        protected override void LoadContent()
        {
            base.LoadContent();

            screen = new Point(960, 540);
            ApplyResolutionSettings(false, true);


            _teamColor = TeamColor.Red;  // Of de standaard kleur die je wil gebruiken
            selectedUnits = new List<UnitType>();
            BoardState startingBoardState = new BoardState();
            _gameBoard = new GameBoard(startingBoardState);

            //AssetManager.AudioManager.PlaySong("main_menu", true);

            GameStateManager.AddGameState(GameStateManager.LOBBY_JOIN_OR_CREATE_STATE, new LobbyJoinOrCreateState());
            GameStateManager.AddGameState(GameStateManager.LOBBY_CREATE_GAME_STATE, new LobbyCreateGameState());
            GameStateManager.AddGameState(GameStateManager.LOBBY_JOIN_GAME_STATE, new LobbyJoinGameState());
            GameStateManager.AddGameState(GameStateManager.LOBBY_WAIT_FOR_PLAYERS_STATE, new LobbyWaitForPlayersState());
            GameStateManager.AddGameState(GameStateManager.UNIT_SELECT_STATE, new UnitSelectionState());
            GameStateManager.AddGameState(GameStateManager.UNIT_PLACE_STATE, new UnitPlacementState(_gameBoard, _teamColor, selectedUnits));
            GameStateManager.AddGameState(GameStateManager.GAME_STATE, new GameState());

            GameStateManager.AddGameState(GameStateManager.TITLE_SCREEN, new TitleScreen());
            GameStateManager.AddGameState(GameStateManager.LOGIN, new LoginScreen());
            GameStateManager.AddGameState(GameStateManager.SIGNUP, new SignUpScreen());

            GameStateManager.AddGameState(GameStateManager.WIN_SCREEN, new WinScreen());
            GameStateManager.AddGameState(GameStateManager.DRAW_SCREEN, new DrawScreen());

            GameStateManager.AddGameState(GameStateManager.GAMEOVER_SCREEN, new GameOverScreen());

            GameStateManager.AddGameState(GameStateManager.SETTINGS_SCREEN, new SettingsScreen());


            GameStateManager.SwitchTo(GameStateManager.UNIT_SELECT_STATE); //TODO: change back to title screen before merge

            // GameStateManager.SwitchTo(GameStateManager.LOBBY_JOIN_OR_CREATE_STATE);

        }

        protected override void OnExiting(object sender, EventArgs args)
        {
            base.OnExiting(sender, args);

            SocketClient.Instance.SendDataPacket(new LeaveRoomData());
        }
    }
}
