using Blok3Game.Engine.GameObjects;
using Microsoft.Xna.Framework;
using Blok3Game.Board;
using Blok3Game.Engine;
using Blok3Game.Units;
using Blok3Game.Engine.UI;
using Blok3Game.Engine.Helpers;
using System;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace Blok3Game.GameStates;

public enum TurnStates
{
    OpponentsTurn,
    MyTurn,
    SelectedUnit,
    UnitMoving,
    UnitAttacking
}

public enum TeamColor
{
    Red,
    Blue
}

public class GameState : GameObjectList
{
    GameBoard gameBoard;
    private int _selectedUnit { get; set; }
    private Rectangle _selectedUnitRectangle;
    int selectedTower;
    int currentTurnInCycle = 0; //goes from 0 to 5 for array
    bool turnIsChecked = false;
    bool moveUsedThisTurn = false;
    bool actionUsedThisTurn = false;
    Unit[] allUnits = new Unit[6];
    Tower[] allTowers = new Tower[2];
    UnitManager unitManager = new UnitManager();
    TurnStates turnState = TurnStates.MyTurn;
    Vector2Int mouseGridPos;
    Button MoveButton;
    Button AttackButton;
    Button EndTurnButton;

    Rectangle[] _moveableTiles;
    Rectangle[] _attackableTiles;

    private static readonly Texture2D SelectedUnitOverlay = GameEnvironment.AssetManager.GetSprite("Images/Tiles/TileOverlaySelectedUnit");
    private static readonly Texture2D AttackableTilesOverlay = GameEnvironment.AssetManager.GetSprite("Images/Tiles/TileOverlayAttack");
    private static readonly Texture2D MoveableTilesOverlay = GameEnvironment.AssetManager.GetSprite("Images/Tiles/TileOverlayMovement");

    public GameState() : base()
    {
        MoveButton = new Button(new Vector2(GameEnvironment.Screen.X / 4 - 50, GameEnvironment.Screen.Y / 2 - 100), 1f, "MenuButton");
        MoveButton.Text = "Move_Selected_Unit";
        MoveButton.Clicked += (sender) =>
        {
            if (turnState == TurnStates.SelectedUnit && !moveUsedThisTurn)
            {
                turnState = TurnStates.UnitMoving;
            }
        };
        Add(MoveButton);

        AttackButton = new Button(new Vector2(GameEnvironment.Screen.X / 4 - 50, GameEnvironment.Screen.Y / 2 + 100), 1f, "MenuButton");
        AttackButton.Text = "Attack_with_selected_Unit";
        AttackButton.Clicked += (sender) =>
        {
            if (turnState == TurnStates.SelectedUnit && !actionUsedThisTurn)
            {
                turnState = TurnStates.UnitAttacking;
            }
        };
        Add(AttackButton);

        EndTurnButton = new Button(new Vector2(GameEnvironment.Screen.X / 4 - 50, GameEnvironment.Screen.Y / 2), 1f, "MenuButton");
        EndTurnButton.Text = "End turn";
        EndTurnButton.Clicked += (sender) =>
        {
            if (turnState == TurnStates.SelectedUnit)
            {
                currentTurnInCycle++;
                if(currentTurnInCycle == 2) //if all units have taken their action, should be 6 when we use all units
                {
                    currentTurnInCycle = 0; //resets cycle
                }
                setSelectedUnit(currentTurnInCycle);
                actionUsedThisTurn = false;
                moveUsedThisTurn = false;
                turnIsChecked = false;
            }
        };
        Add(EndTurnButton);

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

        ColorAssignment(myUnits, TeamColor.Blue);
        ColorAssignment(opponentUnits, TeamColor.Red);
        ColorAssignment(myTower, TeamColor.Blue);
        ColorAssignment(opponentTower, TeamColor.Red);

        BoardState startingBoardState = new BoardState(allUnits, myUnits, opponentUnits, myTower, opponentTower);

        gameBoard = new GameBoard(startingBoardState);

        Vector2Int ScreenMinusBoard = new Vector2Int(GameEnvironment.Screen) - gameBoard.BoardSize * gameBoard.TileSize;
        Vector2Int newBoardPosition = ScreenMinusBoard - new Vector2Int(ScreenMinusBoard.Y / 2, ScreenMinusBoard.Y / 4);
        gameBoard.SetPosition(newBoardPosition);

        Add(gameBoard);

        int unitArraySize = 2;

        sort(allUnits, unitArraySize);
        setSelectedUnit(currentTurnInCycle);
    }

    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        base.Draw(gameTime, spriteBatch);

        DrawUI(spriteBatch);
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        turnCheck(); //does the setSelectedUnit function, instead of doing this in update,
        //we could do this at the end of each attack or move, but im not sure which of the 2 is better
    }
    public override void HandleInput(InputHelper inputHelper)
    {
        base.HandleInput(inputHelper);
        mouseGridPos = gameBoard.ScreenPositionToGridPosition(inputHelper.MousePosition);

        if (inputHelper.MouseLeftButtonPressed &&
        mouseGridPos.X >= 0 && mouseGridPos.X < gameBoard.BoardSize.X
        && mouseGridPos.Y >= 0 && mouseGridPos.Y < gameBoard.BoardSize.Y)
        {
            if (turnState == TurnStates.MyTurn || turnState == TurnStates.SelectedUnit)
            {
                //SelectUnit();
            }
            if (turnState == TurnStates.UnitMoving)
            {
                MoveUnit();
            }
            if (turnState == TurnStates.UnitAttacking)
            {
                AttackUnit();
                AttackTower();
            }
        }

    }

    private bool setSelectedUnit(int unitToSelect)
    {
        if (unitToSelect < 0 || unitToSelect > allUnits.Length)
        {
            return false;
        }
        turnState = TurnStates.SelectedUnit;
        _selectedUnit = unitToSelect;
        Vector2Int unitScreenPosition = gameBoard.GridPositionToScreenPosition(allUnits[unitToSelect].Position);
        _selectedUnitRectangle = new Rectangle(
            unitScreenPosition.X,
            unitScreenPosition.Y,
            SelectedUnitOverlay.Width,
            SelectedUnitOverlay.Height);

        SetReachableTiles();
        SetAttackableTiles();
        return true;
    }

    private void SetReachableTiles()
    {
        Vector2Int[] reachableTiles = gameBoard.GetReachableSquares(allUnits[_selectedUnit].Position, allUnits[_selectedUnit].UnitType.Movement);
        List<Rectangle> moveableTiles = new List<Rectangle>();
        foreach (Vector2Int tile in reachableTiles)
        {
            if (allUnits[_selectedUnit].Position.Equals(tile))
            {
                continue;
            }
            Vector2Int tileScreenPosition = gameBoard.GridPositionToScreenPosition(tile);
            Rectangle tileRectangle = new Rectangle(tileScreenPosition.X, tileScreenPosition.Y, MoveableTilesOverlay.Width, MoveableTilesOverlay.Height);
            moveableTiles.Add(tileRectangle);
        }
        _moveableTiles = moveableTiles.ToArray();
    }

    private void SetAttackableTiles()
    {
        Vector2Int[] reachableTiles = gameBoard.GetAttackableSquares(allUnits[_selectedUnit].Position, allUnits[_selectedUnit].UnitType.AttackRange);
        List<Rectangle> attackableTiles = new List<Rectangle>();
        foreach (Vector2Int tile in reachableTiles)
        {
            if (allUnits[_selectedUnit].Position.Equals(tile))
            {
                continue;
            }
            Vector2Int tileScreenPosition = gameBoard.GridPositionToScreenPosition(tile);
            Rectangle tileRectangle = new Rectangle(tileScreenPosition.X, tileScreenPosition.Y, MoveableTilesOverlay.Width, MoveableTilesOverlay.Height);
            attackableTiles.Add(tileRectangle);
        }
        _attackableTiles = attackableTiles.ToArray();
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
                setSelectedUnit(i);
                return true;
            }
        }
        turnState = TurnStates.MyTurn;
        return false;
    }

    public bool AttackUnit()
    {
        for (var i = 0; i < 2; i++)
        {
            if (i == _selectedUnit)
            {
                continue;
            }
            if (!allUnits[i].IsAlive)
            {
                continue;
            }
            if (mouseGridPos.Equals(allUnits[i].Position))
            {
                if (allUnits[_selectedUnit].Attack(allUnits[i]))
                {
                    turnState = TurnStates.MyTurn;
                    turnIsChecked = false;
                    actionUsedThisTurn = true;
                    Console.Write("Enemy hit");
                    return true;
                }
            }
        }
        turnState = TurnStates.SelectedUnit;
        return false;
    }

    public bool AttackTower()
    {
        for (var i = 0; i < 2; i++)
        {
            if (mouseGridPos.Equals(allTowers[i].Position))
            {
                if (allUnits[_selectedUnit].Attack(allTowers[i]))
                {
                    turnState = TurnStates.MyTurn;
                    turnIsChecked = false;
                    actionUsedThisTurn = true;
                    Console.Write("Tower hit" + allTowers[i].TowerCurrentHP);
                    return true;
                }
            }
        }
        turnState = TurnStates.SelectedUnit;
        turnIsChecked = false;
        return false;
    }

    public bool MoveUnit()
    {
        for (var i = 0; i < 2; i++)
        {
            if (allUnits[i].IsAlive && allUnits[i].Position.Equals(mouseGridPos))
            {
                turnState = TurnStates.SelectedUnit;
                turnIsChecked = false;
                return false;
            }
        }

        for (var i = 0; i < 2; i++)
        {
            if (allTowers[i].IsAlive && allTowers[i].Position.Equals(mouseGridPos))
            {
                turnState = TurnStates.SelectedUnit;
                turnIsChecked = false;
                return false;
            }
        }
        turnState = TurnStates.MyTurn;
        turnIsChecked = false;
        moveUsedThisTurn = true;
        allUnits[_selectedUnit].Move(mouseGridPos);
        return true;
    }

    void DrawUI(SpriteBatch spriteBatch)
    {

        DrawTileOverlays(spriteBatch);
    }

    void DrawTileOverlays(SpriteBatch spriteBatch)
    {
        if (turnState == TurnStates.SelectedUnit || turnState == TurnStates.UnitMoving || turnState == TurnStates.UnitAttacking)
        {
            spriteBatch.Draw(SelectedUnitOverlay, _selectedUnitRectangle, Color.White);
        }

        if (turnState == TurnStates.UnitMoving)
        {
            foreach (Rectangle tile in _moveableTiles)
            {
                spriteBatch.Draw(MoveableTilesOverlay, tile, Color.White);
            }
        }

        if (turnState == TurnStates.UnitAttacking)
        {
            foreach (Rectangle tile in _attackableTiles)
            {
                spriteBatch.Draw(AttackableTilesOverlay, tile, Color.White);
            }
        }
    }

    public void sort(Unit[] array, int arraySize)
    {
        for(var i = 0; i < arraySize - 1; i++)
        {
            for(var j = 0; j < arraySize - 1; j++)
            {
                if(array[j].UnitType.Initiative < array[j + 1].UnitType.Initiative)
                {
                    Unit temp = array[j];
                    array[j] = array[j + 1];
                    array[j + 1] = temp;
                }
            }
        }
            //Console.Write("int" + allUnits[0].UnitType.Initiative);
            //Console.Write("int" + allUnits[1].UnitType.Initiative);
            //Console.Write("int" + allUnits[2].UnitType.Initiative);
            //Console.Write("int" + allUnits[3].UnitType.Initiative);
            //Console.Write("int" + allUnits[4].UnitType.Initiative);
            //Console.Write("int" + allUnits[5].UnitType.Initiative);
    }

    public void turnCheck()
    {
        if(!turnIsChecked)
        {
        setSelectedUnit(currentTurnInCycle);
        turnIsChecked = true;
        //this makes it so the turn state doesnt become selectunit after the attack or move button is clicked
        //it should remain attacl/move until those actions have been done, and then become selectunit
        //i tried simply putting the setSelectedUnit function where i put turnIsChecked = true, because that is better coding quality
        //but that causes a bug with the blue selection tiles
        //TODO: Figure out how to fix this so i can improve code quality
        }
    }
}
