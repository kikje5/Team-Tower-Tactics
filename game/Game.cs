using System;
using Blok3Game.Engine.AssetHandler;
using Blok3Game.Engine.JSON;
using Blok3Game.Engine.SocketIOClient;
using Blok3Game.GameStates;
using Blok3Game.Units;
using Microsoft.Xna.Framework;

namespace BaseProject
{
    public class Game : GameEnvironment
    {

        public int _towerHP;


        protected override void LoadContent()
        {
            base.LoadContent();

            screen = new Point(960, 540);
            ApplyResolutionSettings(true, true);

            //AssetManager.AudioManager.PlaySong("main_menu", true);

            GameStateManager.AddGameState(GameStateManager.LOBBY_JOIN_OR_CREATE_STATE, new LobbyJoinOrCreateState());
            GameStateManager.AddGameState(GameStateManager.LOBBY_CREATE_GAME_STATE, new LobbyCreateGameState());
            GameStateManager.AddGameState(GameStateManager.LOBBY_JOIN_GAME_STATE, new LobbyJoinGameState());
            GameStateManager.AddGameState(GameStateManager.LOBBY_WAIT_FOR_PLAYERS_STATE, new LobbyWaitForPlayersState());
            GameStateManager.AddGameState(GameStateManager.UNIT_SELECT_STATE, new UnitSelectionState());
            GameStateManager.AddGameState(GameStateManager.UNIT_PLACE_STATE, new UnitPlacementState());
            GameStateManager.AddGameState(GameStateManager.GAME_STATE, new GameState());

            GameStateManager.AddGameState(GameStateManager.TITLE_SCREEN, new TitleScreen());
            GameStateManager.AddGameState(GameStateManager.LOGIN, new LoginScreen());
            GameStateManager.AddGameState(GameStateManager.SIGNUP, new SignUpScreen());

            GameStateManager.AddGameState(GameStateManager.WIN_SCREEN, new WinScreen());

            GameStateManager.AddGameState(GameStateManager.GAMEOVER_SCREEN, new GameOverScreen());


            GameStateManager.SwitchTo(GameStateManager.TITLE_SCREEN);

            // GameStateManager.SwitchTo(GameStateManager.LOBBY_JOIN_OR_CREATE_STATE);

        }

        protected override void OnExiting(object sender, EventArgs args)
        {
            base.OnExiting(sender, args);

            SocketClient.Instance.SendDataPacket(new LeaveRoomData());
        }


        public bool Update(Unit unit, Tower tower)
        {
                // blue wins.
              if (_towerHP <= 0 && tower.TeamColor == TeamColor.Red)
            {
                GameEnvironment.GameStateManager.SwitchTo(GameStateManager.WIN_SCREEN);
                return true;
            }
                // Red wins.
            else if (_towerHP <= 0 && tower.TeamColor == TeamColor.Blue)
            {
                GameEnvironment.GameStateManager.SwitchTo(GameStateManager.WIN_SCREEN);
                return true;
            }
            
                return false;
        }

    }
}
