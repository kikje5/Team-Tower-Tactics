using Blok3Game.Engine.GameObjects;
using Microsoft.Xna.Framework;
using Blok3Game.Board;
using Blok3Game.Engine;

namespace Blok3Game.GameStates;

public class GameState : GameObjectList
{
    GameBoard gameBoard;
    public GameState() : base()
    {
        gameBoard = new GameBoard();
        Vector2Int ScreenMinusBoard = new Vector2Int(GameEnvironment.Screen) - gameBoard.BoardSize * gameBoard.TileSize;
        Vector2Int newBoardPosition = ScreenMinusBoard - new Vector2Int(ScreenMinusBoard.Y / 2, ScreenMinusBoard.Y / 4);

        gameBoard.SetPosition(newBoardPosition);
        Add(gameBoard);
    }
}
