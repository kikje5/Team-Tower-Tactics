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
    int selectedUnit;
    int selectedTower;
    Unit[] allUnits = new Unit[6];
    Tower[] allTowers = new Tower[2];
    UnitManager unitManager = new UnitManager();
    string selectionState = "pick unit";
    Vector2Int mouseGridPos;

    public GameState() : base()
    {
        int UnitAmount = 3;
        Unit[] myUnits = new Unit[UnitAmount];
        myUnits[0] = new Unit(unitManager.Kamikaze, new Vector2Int(4, 4)); //testing for knight guy :D 
        //myUnits[1] = new Unit(unitManager.Kamikaze, new Vector2Int(10, 10));
        //myUnits[2] = new Unit(unitManager.Kamikaze, new Vector2Int(10, 10));

        Unit[] opponentUnits = new Unit[UnitAmount];
        opponentUnits[0] = new Unit(unitManager.KnightGuy, new Vector2Int(5, 5));
        //opponentUnits[1] = new Unit(unitManager.Kamikaze, new Vector2Int(10, 10));
        //opponentUnits[2] = new Unit(unitManager.Kamikaze, new Vector2Int(10, 10));

        allUnits[0] = myUnits[0];
        //allUnits[1] = myUnits[1];
        //allUnits[2] = myUnits[2];
        allUnits[1] = opponentUnits[0];
        //allUnits[4] = opponentUnits[1];
        //allUnits[5] = opponentUnits[2];

        Tower myTower = new Tower(new Vector2Int(1, 1), 15, 0, "Images/Towers/BlueTower");
        Tower opponentTower = new Tower(new Vector2Int(2, 2), 15, 0, "Images/Towers/RedTower");

        allTowers[0] = myTower;
        allTowers[1] = opponentTower;

        BoardState startingBoardState = new BoardState(myUnits, opponentUnits, myTower, opponentTower);

        gameBoard = new GameBoard(startingBoardState);

        Vector2Int ScreenMinusBoard = new Vector2Int(GameEnvironment.Screen) - gameBoard.BoardSize * gameBoard.TileSize;
        Vector2Int newBoardPosition = ScreenMinusBoard - new Vector2Int(ScreenMinusBoard.Y / 2, ScreenMinusBoard.Y / 4);
        gameBoard.SetPosition(newBoardPosition);

        Add(gameBoard);
        Add(tower = new Tower(new Vector2(500, 500), 15, 5));


    }

    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        base.Draw(gameTime, spriteBatch);
    }

    public override void HandleInput(InputHelper inputHelper)
    {
        base.HandleInput(inputHelper);
        mouseGridPos = gameBoard.ScreenPositionToGridPosition(inputHelper.MousePosition);
        if (selectionState == "pick unit")
        {
            if (inputHelper.MouseLeftButtonPressed)
            {
                SelectUnit();
            }
        }
        else if (selectionState == "pick target")
        {
            if (inputHelper.MouseLeftButtonPressed)
            {
                AttackUnit();
                AttackTower();
            }
            else if (inputHelper.KeyPressed(Microsoft.Xna.Framework.Input.Keys.Space))
            {
                MoveUnit();
            }
        }
    }

    public bool SelectUnit()
    {
        for (var i = 0; i < 2; i++)
        {
            if (!allUnits[i].IsAlive)
            {
                continue;
            }
            if (mouseGridPos.Equals(allUnits[i].Position))
            {
                selectedUnit = i;
                selectionState = "pick target";
                return true;
            }
        }
        return false;
    }

    public bool AttackUnit()
    {
        selectionState = "pick unit";
        for (var i = 0; i < 2; i++)
        {
            if (i == selectedUnit)
            {
                continue;
            }
            if (!allUnits[i].IsAlive)
            {
                continue;
            }
            if (mouseGridPos.Equals(allUnits[i].Position))
            {
                if (allUnits[selectedUnit].Attack(allUnits[i]))
                {
                    Console.Write("Enemy hit");
                    return true;
                }
            }
        }
        return false;
    }

    public bool AttackTower()
    {
        selectionState = "pick unit";
        for (var i = 0; i < 2; i++)
        {
            if (mouseGridPos.Equals(allTowers[i].Position))
            {
                if (allUnits[selectedUnit].Attack(allTowers[i]))
                {
                    Console.Write("Tower hit" + allTowers[i].TowerCurrentHP);
                    return true;
                }
            }
        }
        return false;
    }

    public bool MoveUnit()
    {
        for (var i = 0; i < 2; i++)
        {
            if (allUnits[i].IsAlive && allUnits[i].Position.Equals(mouseGridPos))
            {
                return false;
            }
        }
        for (var i = 0; i < 2; i++)
        {
            if (allTowers[i].IsAlive && allTowers[i].Position.Equals(mouseGridPos))
            {
                return false;
            }
        }
        selectionState = "pick unit";
        allUnits[selectedUnit].Move(mouseGridPos);
        return true;
    }
}
