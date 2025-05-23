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
using System.Timers;
using System.Diagnostics;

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
    bool moveUsedThisTurn = false;
    Stopwatch turnTimeElapsed = new Stopwatch();
    /*I used a stopwatch instead of a timer because it allows me to access the elapsed time (which a Timer does'nt do)
    This is important because we can use it to warn a player about their turn time and show them the time left
    the Timer only lets us activate a function when it reaches 0, the Stopwatch lets us use an if statement to activate functions at seperate moments
    And we can use the timeElapsed as to show the remaining turnTime (timeLeft = maxTurnTime - turnTimeElapsed.ElapsedMilliseconds*/
    bool actionUsedThisTurn = false;
    int currentUnitAmount = 2;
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
                EndTurn();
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

        int unitArraySize = currentUnitAmount;

        SortTurnOrder(allUnits, unitArraySize);
        setSelectedUnit(currentTurnInCycle);

        turnTimeElapsed.Start();
    }

    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        base.Draw(gameTime, spriteBatch);

        DrawUI(spriteBatch);
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        if (turnTimeElapsed.ElapsedMilliseconds >= 12000) //12000 milliseconds = 2 minutes
        {
            EndTurn();
            CheckWinConditions(allUnits, allTowers[1], allTowers[0], allUnits[_selectedUnit].TeamColor);
        }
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
        for (var i = 0; i < currentUnitAmount; i++)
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
        for (var i = 0; i < currentUnitAmount; i++)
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
                    EndAttackAction();
                    Console.Write("Enemy hit");
                    CheckWinConditions(allUnits, allTowers[1], allTowers[0], allUnits[_selectedUnit].TeamColor);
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
                    EndAttackAction();
                    Console.Write("Tower hit" + allTowers[i].TowerCurrentHP);
                    CheckWinConditions(allUnits, allTowers[1], allTowers[0], allUnits[_selectedUnit].TeamColor);
                    return true;
                }
            }
        }
        turnState = TurnStates.SelectedUnit;
        setSelectedUnit(currentTurnInCycle);
        return false;
    }

    public bool MoveUnit()
    {
        for (var i = 0; i < currentUnitAmount; i++)
        {
            if (allUnits[i].Position.Equals(mouseGridPos))
            {
                MoveUnitFail();
                return false;
            }
        }

        for (var i = 0; i < 2; i++)
        {
            if (allTowers[i].Position.Equals(mouseGridPos))
            {
                MoveUnitFail();
                return false;
            }
        }
        turnState = TurnStates.MyTurn;
        if(allUnits[_selectedUnit].Move(mouseGridPos))
        {
            moveUsedThisTurn = true;
            setSelectedUnit(currentTurnInCycle);
            return true;
        }
        MoveUnitFail();
        return false;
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
    public void ColorAssignment(Unit[] targetUnitArray, TeamColor teamColor)
    {
        for(var i = 0; i < 1; i++) //1 should be 3, but right now we are testing with 2 units on the board
        {
            targetUnitArray[i].TeamColor = teamColor;
        }
    }

    public void ColorAssignment(Tower targetTower, TeamColor teamColor)
    {
        targetTower.TeamColor = teamColor;
    }

    /*public void SortTurnOrderBubble(Unit[] array, int arraySize) //Old way to sort turn order (gonna keep it just incase)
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
                    //TODO: Find a better algorithm
                }
            }
        }
    }*/

    public void SortTurnOrder(Unit[] array, int arraySize) //used to sort the allUnitsArray based on initiative
    //TODO: TEST
    //source: https://www.youtube.com/watch?v=8mJ-OhcfpYg
    {
        for(var i = 1; i < arraySize; i++)
        {
            var temp = array[i];
            int j = i - 1;

            while(j >= 0 && array[j].UnitType.Initiative < temp.UnitType.Initiative)
            {
                array[j + 1] = array[j];
                j--;
            }
            array[j + 1] = temp;
        }
    }

    public void EndTurn()
    {
        actionUsedThisTurn = false;
        moveUsedThisTurn = false;
        turnTimeElapsed.Restart();
        CheckWinConditions(allUnits, allTowers[1], allTowers[0], allUnits[_selectedUnit].TeamColor);
        NextTurn();
    }

    public void NextTurn()
    //If the currentTurnInCycle equals 6, it means all units(0 to 5) took their turn
    //This functions sets the currentTurnInCycle back to 0 when this happens to start a new cycle
    {
        currentTurnInCycle++;
        if(currentTurnInCycle == currentUnitAmount) //if all units have taken their action, should be 6 when we use all units
        {
            currentTurnInCycle = 0; //resets cycle
        }
        setSelectedUnit(currentTurnInCycle);

        if(!allUnits[currentTurnInCycle].IsAlive && NextTurnFailSafe()) //If the enemy is Dead, repeats this function to skip their turn
        {
            NextTurn();
        }
    }

    public void EndAttackAction()
    {
        turnState = TurnStates.MyTurn;
        setSelectedUnit(currentTurnInCycle);
        actionUsedThisTurn = true;
    }

    public void MoveUnitFail()
    {
        turnState = TurnStates.SelectedUnit;
        setSelectedUnit(currentTurnInCycle);
    }

    public bool NextTurnFailSafe()
    {
        for(var i = 0; i < currentUnitAmount; i++) //Loops trough all units
        {
            if(allUnits[i].IsAlive) //If atleast 1 unit is alive
            {
                return true;
            }
        }
        return false;
    }

    public void OnTimedEvent(Object source, ElapsedEventArgs e)
    {
        //EndTurn();
    }
    public bool CheckWinConditions(Unit[] allUnits, Tower opponentTower, Tower myTower, TeamColor playerTeam)
    {

        // Red losses.
        if (opponentTower.TowerCurrentHP <= 0)
        {
            if (playerTeam == TeamColor.Red)
            {

                GameEnvironment.GameStateManager.SwitchTo(GameStateManager.GAMEOVER_SCREEN);
            }
            else
            {
                GameEnvironment.GameStateManager.SwitchTo(GameStateManager.WIN_SCREEN);
            }
            return true;
        }
        // blue losses.
        if (myTower.TowerCurrentHP <= 0)
        {
            if (playerTeam == TeamColor.Blue)
            {
                GameEnvironment.GameStateManager.SwitchTo(GameStateManager.GAMEOVER_SCREEN);
            }

            else
            {
                GameEnvironment.GameStateManager.SwitchTo(GameStateManager.WIN_SCREEN);
            }
            return true;
        }

        bool redHasUnits = false;
        bool blueHasUnits = false;


        foreach (var unit in allUnits)
        {
            if (unit == null) // if index for unit is null than continue.
                continue;

            if (unit.TeamColor == TeamColor.Red && unit.IsAlive)
            {
                redHasUnits = true;
            }

            else if (unit.TeamColor == TeamColor.Blue && unit.IsAlive)
            {
                blueHasUnits = true;
            }
        }
        // when red has no units left, show gameover.
        if (!redHasUnits)
        {
            if (playerTeam == TeamColor.Red)
            {
                GameEnvironment.GameStateManager.SwitchTo(GameStateManager.GAMEOVER_SCREEN);
            }
            else
            {
                GameEnvironment.GameStateManager.SwitchTo(GameStateManager.WIN_SCREEN);
            }
            return true;
        }
        // when blue has no units left, show gameover.
        if (!blueHasUnits)
        {
            if (playerTeam == TeamColor.Blue)
            {
                GameEnvironment.GameStateManager.SwitchTo(GameStateManager.GAMEOVER_SCREEN);
            }
            else
            {
                GameEnvironment.GameStateManager.SwitchTo(GameStateManager.WIN_SCREEN);

            }
            return true;
        }
        // checks for both teams if kamikaze is lastunit -->
        // if true and last unit of both teams kills eachother, than show draw
        bool lastActionWasKamikaze = false;

        if (lastActionWasKamikaze && !redHasUnits && !blueHasUnits)
        {
            GameEnvironment.GameStateManager.SwitchTo(GameStateManager.DRAW_SCREEN);
        }
        return false;
    }
}
