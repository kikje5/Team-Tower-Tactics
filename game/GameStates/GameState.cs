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
using Blok3Game.Engine.JSON;
using Blok3Game.Engine.SocketIOClient;

namespace Blok3Game.GameStates;

public enum TurnStates
{
    OpponentsTurn,
    MyTurn,
    UnitMoving,
    UnitAttacking,
    LookingAtUnitStats
}

public enum TeamColor
{
    Red,
    Blue
}

public class GameState : GameObjectList
{
    private bool _isBeginningPlayer = false;

    private TeamColor _myColor;
    private GameBoard _gameBoard;
    private int _selectedUnit { get; set; }
    private Rectangle _selectedUnitRectangle;
    int currentTurnInCycle = 0; //goes from 0 to 5 for array
    bool moveUsedThisTurn = false;
    bool actionUsedThisTurn = false;
    int currentUnitAmount = 2;
    Unit[] turnOrder = new Unit[2];
    Unit[] BeginningPlayerUnits = new Unit[1];
    Unit[] SecondPlayerUnits = new Unit[1];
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
        SocketClient.Instance.SubscribeToDataPacket<MovementData>(HandleMovementData);
        SocketClient.Instance.SubscribeToDataPacket<AttackPacket>(OnAttackDataReceived);

        MoveButton = new Button(new Vector2(GameEnvironment.Screen.X / 4 - 50, GameEnvironment.Screen.Y / 2 - 100), 1f, "MenuButton");
        MoveButton.Text = "Move_Selected_Unit";
        MoveButton.Clicked += (sender) =>
        {
            if (turnState == TurnStates.MyTurn && !moveUsedThisTurn)
            {
                turnState = TurnStates.UnitMoving;
            }
        };
        Add(MoveButton);

        AttackButton = new Button(new Vector2(GameEnvironment.Screen.X / 4 - 50, GameEnvironment.Screen.Y / 2 + 100), 1f, "MenuButton");
        AttackButton.Text = "Attack_with_selected_Unit";
        AttackButton.Clicked += (sender) =>
        {
            if (turnState == TurnStates.MyTurn && !actionUsedThisTurn)
            {
                turnState = TurnStates.UnitAttacking;
            }
        };
        Add(AttackButton);

        EndTurnButton = new Button(new Vector2(GameEnvironment.Screen.X / 4 - 50, GameEnvironment.Screen.Y / 2), 1f, "MenuButton");
        EndTurnButton.Text = "End turn";
        EndTurnButton.Clicked += (sender) =>
        {
            if (turnState == TurnStates.MyTurn)
            {
                EndTurn();
            }
        };
        Add(EndTurnButton);

        BoardState startingBoardState = new BoardState();

        _gameBoard = new GameBoard(startingBoardState);

        SetStartingBoard();

        Vector2Int ScreenMinusBoard = new Vector2Int(GameEnvironment.Screen) - _gameBoard.BoardSize * _gameBoard.TileSize;
        Vector2Int newBoardPosition = ScreenMinusBoard - new Vector2Int(ScreenMinusBoard.Y / 2, ScreenMinusBoard.Y / 4);
        _gameBoard.SetPosition(newBoardPosition);

        Add(_gameBoard);
    }

    //* Starting functions
    public void StartGame(bool isBeginningPlayer)
    {
        Console.WriteLine("Starting game...");

        Console.WriteLine(isBeginningPlayer);
        _isBeginningPlayer = isBeginningPlayer;
        Console.WriteLine("is beginning player: " + _isBeginningPlayer);
        if (_isBeginningPlayer)
        {
            _myColor = TeamColor.Blue;
        }
        else
        {
            _myColor = TeamColor.Red;
        }

        SortTurnOrder(turnOrder);

        setSelectedUnit(0);
    }

    private void SetStartingBoard()
    {
        Tower beginningPlayerTower = new Tower(new Vector2Int(1, 1), 15, 0, "Images/Towers/BlueTower");
        Tower secondPlayerTower = new Tower(new Vector2Int(6, 6), 15, 0, "Images/Towers/RedTower");

        BeginningPlayerUnits[0] = new Unit(unitManager.Kamikaze, new Vector2Int(4, 1)); //testing for knight guy :D
        SecondPlayerUnits[0] = new Unit(unitManager.KnightGuy, new Vector2Int(5, 6));

        turnOrder[0] = BeginningPlayerUnits[0];
        turnOrder[1] = SecondPlayerUnits[0];

        allTowers[0] = beginningPlayerTower;
        allTowers[1] = secondPlayerTower;

        ColorAssignment(BeginningPlayerUnits, TeamColor.Blue);
        ColorAssignment(SecondPlayerUnits, TeamColor.Red);
        ColorAssignment(beginningPlayerTower, TeamColor.Blue);
        ColorAssignment(secondPlayerTower, TeamColor.Red);

        BoardState startingBoardState = new BoardState(BeginningPlayerUnits, SecondPlayerUnits, beginningPlayerTower, secondPlayerTower);

        _gameBoard.SetStartingBoardState(startingBoardState);
    }

    //* IGameLoopObject functions

    public override void HandleInput(InputHelper inputHelper)
    {
        base.HandleInput(inputHelper);
        mouseGridPos = _gameBoard.ScreenPositionToGridPosition(inputHelper.MousePosition);

        if (inputHelper.MouseLeftButtonPressed &&
        mouseGridPos.X >= 0 && mouseGridPos.X < _gameBoard.BoardSize.X
        && mouseGridPos.Y >= 0 && mouseGridPos.Y < _gameBoard.BoardSize.Y)
        {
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

    public override void Reset()
    {
        SetStartingBoard();
    }

    //* Draw functions

    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        base.Draw(gameTime, spriteBatch);

        DrawUI(spriteBatch);
    }

    void DrawUI(SpriteBatch spriteBatch)
    {

        DrawTileOverlays(spriteBatch);
    }

    void DrawTileOverlays(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(SelectedUnitOverlay, _selectedUnitRectangle, Color.White);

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

    //*Movement functions

    public bool MoveUnit()
    {
        for (var i = 0; i < currentUnitAmount; i++)
        {
            if (turnOrder[i].IsAlive && turnOrder[i].Position.Equals(mouseGridPos))
            {
                turnState = TurnStates.MyTurn;
                return false;
            }
        }

        for (var i = 0; i < 2; i++)
        {
            if (allTowers[i].IsAlive && allTowers[i].Position.Equals(mouseGridPos))
            {
                turnState = TurnStates.MyTurn;
                return false;
            }
        }
        SocketClient.Instance.SendDataPacket(new MovementData()
        {
            GameData = new GameData()
            {
                RoomId = SocketClient.Instance.RoomId,
                IsBeginningPlayer = _isBeginningPlayer
            },
            UnitId = _selectedUnit,
            X = mouseGridPos.X,
            Y = mouseGridPos.Y
        });
        return true;
    }

    private void HandleMovementData(MovementData movementData)
    {
        Vector2Int newPosition = new Vector2Int(movementData.X, movementData.Y);
        turnOrder[movementData.UnitId].Move(newPosition);
        turnState = TurnStates.MyTurn;
        moveUsedThisTurn = true;
        UpdateSelectedUnitRectangle();
    }

    //* Attack functions

    public bool AttackUnit()
    {
        for (var i = 0; i < currentUnitAmount; i++)
        {
            if (i == _selectedUnit)
            {
                continue;
            }
            if (!turnOrder[i].IsAlive)
            {
                continue;
            }
            if (mouseGridPos.Equals(turnOrder[i].Position))
            {
                if (turnOrder[_selectedUnit].Attack(turnOrder[i]))
                {
                    AttackPacket AttackPacket = new AttackPacket()//creates a new packet with data that lowers attacked target's hp and sets their alive status
                    {
                        TeamColor = turnOrder[_selectedUnit].TeamColor,
                        AttackedUnit = turnOrder[i],
                        HealthAfterAttack = turnOrder[i].CurrentHealth,
                        AttackedUnitIsAlive = turnOrder[i].IsAlive,
                        AttackedTower = null,
                        AttackedTowerIsAlive = true //can not be null, so will be true (will not be applied when data is recieved)
                    };
                    SocketClient.Instance.SendDataPacket(AttackPacket);
                    EndAttackAction();
                    Console.Write("Enemy hit");
                    return true;
                }
            }
        }
        turnState = TurnStates.MyTurn;
        return false;
    }

    public bool AttackTower()
    {
        for (var i = 0; i < 2; i++)
        {
            if (mouseGridPos.Equals(allTowers[i].Position))
            {
                if (turnOrder[_selectedUnit].Attack(allTowers[i]))
                {
                    AttackPacket AttackPacket = new AttackPacket() //creates a new packet with data that lowers attacked target's hp and sets their alive status
                    {
                        TeamColor = turnOrder[_selectedUnit].TeamColor,
                        AttackedTower = allTowers[i],
                        HealthAfterAttack = allTowers[i].TowerCurrentHP,
                        AttackedTowerIsAlive = allTowers[i].IsAlive,
                        AttackedUnit = null,
                        AttackedUnitIsAlive = true //Can not be null, so will be true(will not be applied when data is recieved)
                    };
                    SocketClient.Instance.SendDataPacket(AttackPacket);
                    EndAttackAction();
                    Console.Write("Tower hit" + allTowers[i].TowerCurrentHP);
                    return true;
                }
            }
        }
        turnState = TurnStates.MyTurn;
        setSelectedUnit(currentTurnInCycle);
        return false;
    }

    public void EndAttackAction()
    {
        turnState = TurnStates.MyTurn;
        actionUsedThisTurn = true;
    }

    //* Turn Order functions

    private bool setSelectedUnit(int unitToSelect)
    {
        Console.WriteLine("trying to select unit: " + unitToSelect);
        if (unitToSelect < 0 || unitToSelect > turnOrder.Length)
        {
            return false;
        }

        _selectedUnit = unitToSelect;

        UpdateSelectedUnitRectangle();

        SetReachableTiles();
        SetAttackableTiles();
        moveUsedThisTurn = false;
        actionUsedThisTurn = false;

        if (turnOrder[unitToSelect].TeamColor == _myColor)
        {
            turnState = TurnStates.MyTurn;
            Console.WriteLine("it's my turn");
        }
        else
        {
            turnState = TurnStates.OpponentsTurn;
        }
        return true;
    }

    private void UpdateSelectedUnitRectangle()
    {
        Vector2Int unitScreenPosition = _gameBoard.GridPositionToScreenPosition(turnOrder[_selectedUnit].Position);
        _selectedUnitRectangle = new Rectangle(
            unitScreenPosition.X,
            unitScreenPosition.Y,
            SelectedUnitOverlay.Width,
            SelectedUnitOverlay.Height);
    }

    private void SetReachableTiles()
    {
        Vector2Int[] reachableTiles = _gameBoard.GetReachableSquares(turnOrder[_selectedUnit].Position, turnOrder[_selectedUnit].UnitType.Movement);
        List<Rectangle> moveableTiles = new List<Rectangle>();
        foreach (Vector2Int tile in reachableTiles)
        {
            if (turnOrder[_selectedUnit].Position.Equals(tile))
            {
                continue;
            }
            Vector2Int tileScreenPosition = _gameBoard.GridPositionToScreenPosition(tile);
            Rectangle tileRectangle = new Rectangle(tileScreenPosition.X, tileScreenPosition.Y, MoveableTilesOverlay.Width, MoveableTilesOverlay.Height);
            moveableTiles.Add(tileRectangle);
        }
        _moveableTiles = moveableTiles.ToArray();
    }

    private void SetAttackableTiles()
    {
        Vector2Int[] reachableTiles = _gameBoard.GetAttackableSquares(turnOrder[_selectedUnit].Position, turnOrder[_selectedUnit].UnitType.AttackRange, _isBeginningPlayer);
        List<Rectangle> attackableTiles = new List<Rectangle>();
        foreach (Vector2Int tile in reachableTiles)
        {
            if (turnOrder[_selectedUnit].Position.Equals(tile))
            {
                continue;
            }
            Vector2Int tileScreenPosition = _gameBoard.GridPositionToScreenPosition(tile);
            Rectangle tileRectangle = new Rectangle(tileScreenPosition.X, tileScreenPosition.Y, MoveableTilesOverlay.Width, MoveableTilesOverlay.Height);
            attackableTiles.Add(tileRectangle);
        }
        _attackableTiles = attackableTiles.ToArray();
    }


    public void ColorAssignment(Unit[] targetUnitArray, TeamColor teamColor)
    {
        for (var i = 0; i < 1; i++) //1 should be 3, but right now we are testing with 2 units on the board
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

    public void SortTurnOrder(Unit[] array) //used to sort the turnOrderArray based on initiative
    //TODO: TEST
    //source: https://www.youtube.com/watch?v=8mJ-OhcfpYg
    {
        for (var i = 1; i < array.Length; i++)
        {
            var temp = array[i];
            int j = i - 1;

            while (j >= 0 && array[j].UnitType.Initiative < temp.UnitType.Initiative)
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
        NextTurn();
    }

    public void NextTurn()
    //If the currentTurnInCycle equals 6, it means all units(0 to 5) took their turn
    //This functions sets the currentTurnInCycle back to 0 when this happens to start a new cycle
    {
        currentTurnInCycle++;
        if (currentTurnInCycle == currentUnitAmount) //if all units have taken their action, should be 6 when we use all units
        {
            currentTurnInCycle = 0; //resets cycle
        }
        setSelectedUnit(currentTurnInCycle);

        if (!turnOrder[currentTurnInCycle].IsAlive && NextTurnFailSafe()) //If the enemy is Dead, repeats this function to skip their turn
        {
            NextTurn();
        }
    }

    public bool NextTurnFailSafe()
    {
        for (var i = 0; i < currentUnitAmount; i++) //Loops trough all units
        {
            if (turnOrder[i].IsAlive) //If atleast 1 unit is alive
            {
                return true;
            }
        }
        return false;
    }

    public void OnAttackDataReceived(AttackPacket data) //This functions activates when the AttackPacket gets recieved
    {
        // This if statement make's the player only recieve the opponent's packets
        if (data.TeamColor != TeamColor.Blue) //I think the player will always be blue on their client, so it checks that color.

        //TODO: If needed, add an if statement condition to see if the datapacket has already been recieved
        //(I dont know if we need one or if the datapacket only sends one time, and im not sure how to test with only 1 device).
        {
            ApplyDamageData(data); //This function applies the recieved data to lower the attacked target's hp
        }
    }

    public void ApplyDamageData(AttackPacket data) //This function applies the recieved data to lower the attacked target's hp
    {
        if(data.AttackedTower == null) //Meaning a Unit was attacked
        {
            data.AttackedUnit.CurrentHealth = data.HealthAfterAttack;
            data.AttackedUnit.IsAlive = data.AttackedUnitIsAlive;
            return; //Ends the function if the target is an unit
        }
        data.AttackedTower.TowerCurrentHP = data.HealthAfterAttack;
        data.AttackedTower.IsAlive = data.AttackedTowerIsAlive;
    }
}
