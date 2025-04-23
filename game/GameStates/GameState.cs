using Blok3Game.Engine.GameObjects;
using Microsoft.Xna.Framework;
using Blok3Game.Board;
using Blok3Game.Engine;
using Blok3Game.Units;

namespace Blok3Game.GameStates;

public class GameState : GameObjectList
{
    GameBoard gameBoard;
    private Tower tower;



    public GameState() : base()
    {
        int UnitAmount = 3;
        Unit[] myStartingUnits = new Unit[UnitAmount];
        myStartingUnits[0] = null;
        myStartingUnits[1] = null;
        myStartingUnits[2] = null;

        Unit[] opponentStartingUnits = new Unit[UnitAmount];
        opponentStartingUnits[0] = null;
        opponentStartingUnits[1] = null;
        opponentStartingUnits[2] = null;

        Unit myStartingTower = null;
        Unit opponentStartingTower = null;

        BoardState startingBoardState = new BoardState(myStartingUnits, opponentStartingUnits, myStartingTower, opponentStartingTower);


        gameBoard = new GameBoard(startingBoardState);

        Vector2Int ScreenMinusBoard = new Vector2Int(GameEnvironment.Screen) - gameBoard.BoardSize * gameBoard.TileSize;
        Vector2Int newBoardPosition = ScreenMinusBoard - new Vector2Int(ScreenMinusBoard.Y / 2, ScreenMinusBoard.Y / 4);
        gameBoard.SetPosition(newBoardPosition);

        Add(gameBoard);
        Add(tower = new Tower(new Vector2(500, 500), 15, 5));


    }
}
