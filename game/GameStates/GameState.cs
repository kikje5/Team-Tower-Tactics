using Blok3Game.Engine.GameObjects;
using Microsoft.Xna.Framework;
using Blok3Game.Board;
using Blok3Game.Engine;
using Blok3Game.Units;
using Blok3Game.Engine.UI;
using Blok3Game.Engine.Helpers;
using System;
using Microsoft.Xna.Framework.Graphics;

namespace Blok3Game.GameStates;

public class GameState : GameObjectList
{
    GameBoard gameBoard;
    Unit selectedUnit;
    Unit[] allStartingUnits = new Unit[6];
    UnitManager unitManager = new UnitManager();
    string selectionState = "pick unit";
    Vector2Int mouseGridPos;

    public GameState() : base()
    {
        int UnitAmount = 3;
        Unit[] myStartingUnits = new Unit[UnitAmount];
        myStartingUnits[0] = new Unit(unitManager.Kamikaze, new Vector2Int(4, 4));
        //myStartingUnits[1] = new Unit(unitManager.Kamikaze, new Vector2Int(10, 10));
        //myStartingUnits[2] = new Unit(unitManager.Kamikaze, new Vector2Int(10, 10));

        Unit[] opponentStartingUnits = new Unit[UnitAmount];
        opponentStartingUnits[0] = new Unit(unitManager.Kamikaze, new Vector2Int(5, 5));
        //opponentStartingUnits[1] = new Unit(unitManager.Kamikaze, new Vector2Int(10, 10));
        //opponentStartingUnits[2] = new Unit(unitManager.Kamikaze, new Vector2Int(10, 10));

        allStartingUnits[0] = myStartingUnits[0];
        //allStartingUnits[1] = myStartingUnits[1];
        //allStartingUnits[2] = myStartingUnits[2];
        allStartingUnits[1] = opponentStartingUnits[0];
        //allStartingUnits[4] = opponentStartingUnits[1];
        //allStartingUnits[5] = opponentStartingUnits[2];

        Unit myStartingTower = null;
        Unit opponentStartingTower = null;

        BoardState startingBoardState = new BoardState(myStartingUnits, opponentStartingUnits, myStartingTower, opponentStartingTower);

        gameBoard = new GameBoard(startingBoardState);

        Vector2Int ScreenMinusBoard = new Vector2Int(GameEnvironment.Screen) - gameBoard.BoardSize * gameBoard.TileSize;
        Vector2Int newBoardPosition = ScreenMinusBoard - new Vector2Int(ScreenMinusBoard.Y / 2, ScreenMinusBoard.Y / 4);
        gameBoard.SetPosition(newBoardPosition);

        Add(gameBoard);

    }

    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        base.Draw(gameTime, spriteBatch);
    }

    public override void HandleInput(InputHelper inputHelper)
    {
        base.HandleInput(inputHelper);
        mouseGridPos = gameBoard.ScreenPositionToGridPosition(inputHelper.MousePosition);
        if(CheckForSelection(inputHelper))
        {
            SelectUnit();
        }
        else if(CheckForAttack(inputHelper))
        {
            AttackUnit();
        }
        else if(CheckForMovement(inputHelper))
        {
            MoveUnit();
        }
    }

    public bool CheckForSelection(InputHelper inputHelper)
    {
        return selectionState == "pick unit" && inputHelper.MouseLeftButtonPressed;
    }

    public bool CheckForAttack(InputHelper inputHelper)
    {
        return selectionState == "pick target" && inputHelper.MouseLeftButtonPressed;
    }

    public bool CheckForMovement(InputHelper inputHelper)
    {
        return selectionState == "pick target" && inputHelper.KeyPressed(Microsoft.Xna.Framework.Input.Keys.Space);
    }

    public void SelectUnit()
    {
        selectedUnit = null;
        for(var i = 0; i < 2; i++)
        {
            if(CheckForSameSpace(allStartingUnits[i].Position, mouseGridPos))
            {
                selectedUnit = allStartingUnits[i];
                selectionState = "pick target";
            }
        }
    }

    public void AttackUnit()
    {
        for(var i = 0; i < 2; i++)
            {
                if(CheckForSameSpace(allStartingUnits[i].Position, mouseGridPos))
                {
                    if(selectedUnit.Attack(allStartingUnits[i]))
                    {
                        Console.Write("Enemy hit");
                    }
                }
            }
        selectionState = "pick unit";
    }

    public void MoveUnit()
    {
        selectedUnit.Move(mouseGridPos);
        selectionState = "pick unit";
    }


    public bool CheckForSameSpace(Vector2Int target1, Vector2Int target2)
    {
        return Vector2Int.Distance(target1, target2) == 0; //using Distance is dumb, but using == does not work
    }
}
