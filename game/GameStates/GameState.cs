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
using System.Timers;
using System.Diagnostics;
using System.Linq;

namespace Blok3Game.GameStates;

public enum TurnStates
{
    UnitPlacementState,
    OpponentsTurn,
    MyTurn,
    UnitMoving,
    UnitAttacking,
    LookingAtUnitStats,
    UnitSpecial
}

public enum TeamColor
{
    Red,
    Blue
}

public class GameState : GameObjectList
{
    private bool _isBeginningPlayer;
    public bool IsBeginningPlayer
    {
        get { return _isBeginningPlayer; }
        set { _isBeginningPlayer = value; }
    }

    private TeamColor _myColor;
    private GameBoard _gameBoard;
    private int _selectedUnit { get; set; }
    private Rectangle _selectedUnitRectangle;
    int currentTurnInCycle = 0; //goes from 0 to 5 for array
    bool moveUsedThisTurn = false;
    public bool turnEndedSPECIALBRANCHDUPLICATE = false;
    Stopwatch turnTimeElapsed = new Stopwatch();
    /*I used a stopwatch instead of a timer because it allows me to access the elapsed time (which a Timer does'nt do)
    This is important because we can use it to warn a player about their turn time and show them the time left
    the Timer only lets us activate a function when it reaches 0, the Stopwatch lets us use an if statement to activate functions at seperate moments
    And we can use the timeElapsed as to show the remaining turnTime (timeLeft = maxTurnTime - turnTimeElapsed.ElapsedMilliseconds*/
    bool actionUsedThisTurn = false;
    int currentUnitAmount = 6;

    Unit[] turnOrder = new Unit[6];
    Unit[] BeginningPlayerUnits = new Unit[3];
    Unit[] SecondPlayerUnits = new Unit[3];
    TileEffect[] tileEffects = new TileEffect[0];

    Tower[] allTowers = new Tower[2];
    public bool SpecialPacketHasArived = false;
    SpecialActionInput specialActionInputFromPacket;
    UnitManager unitManager = new UnitManager();
    TurnStates turnState = TurnStates.MyTurn;
    Vector2Int mouseGridPos;
    Button MoveButton;
    Button SpecialButton;
    Button AttackButton;
    Button EndTurnButton;
    private Rectangle _transparentSquare;
    private Color _transparentSquareColor;
    private Texture2D _textureTransparentSquare;
    SpriteFont spriteFont = GameEnvironment.AssetManager.Content.Load<SpriteFont>("Fonts/SpriteFont");
    private TextGameObject _noValidMoveTargetText;
    private TextGameObject _noValidAttackTargetText;
    private bool _noValidMoveTarget = false;

    TurnOrderBar turnOrderBar;
    private bool _newTurnOrder = false;
    private bool _noValidAttackTarget = false;

    Rectangle[] _moveableTiles;
    Rectangle[] _attackableTiles;
    Rectangle[] _specialTiles;

    private static readonly Texture2D SelectedUnitOverlay = GameEnvironment.AssetManager.GetSprite("Images/Tiles/TileOverlaySelectedUnit");
    private static readonly Texture2D AttackableTilesOverlay = GameEnvironment.AssetManager.GetSprite("Images/Tiles/TileOverlayAttack");
    private static readonly Texture2D MoveableTilesOverlay = GameEnvironment.AssetManager.GetSprite("Images/Tiles/TileOverlayMovement");

<<<<<<< game/GameStates/GameState.cs

    private List<PlacedGamePieces2> _placedGamePieces;
=======
    private List<PlacedGamePieces> _placedGamePieces;
>>>>>>> game/GameStates/GameState.cs
    private BoardState _boardState;


    public UnitInfoBox InfoBox;
    public TowerInfoBox InfoBoxTower;
    //SpriteFont spriteFont = GameEnvironment.AssetManager.Content.Load<SpriteFont>("Fonts/SpriteFont");


    public GameState() : base()
    {
        SocketClient.Instance.SubscribeToDataPacket<MovementData>(HandleMovementData);
        SocketClient.Instance.SubscribeToDataPacket<AttackPacket>(HandleAttackData);
        SocketClient.Instance.SubscribeToDataPacket<EndTurnPacket>(HandleEndTurnData);
        SocketClient.Instance.SubscribeToDataPacket<SpecialAbilityPacket>(HandleSpecialAbilityData);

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

        SpecialButton = new Button(new Vector2(GameEnvironment.Screen.X / 4 - 50, GameEnvironment.Screen.Y / 2 + 200), 1f, "MenuButton");
        SpecialButton.Text = "Use_Special_Ability";
        SpecialButton.Clicked += (sender) =>
        {
            Console.Write("button works");
            if (turnState == TurnStates.MyTurn && !actionUsedThisTurn)
            {
                turnState = TurnStates.UnitSpecial;
                Console.Write("button if statement works");
            }
        };
        Add(SpecialButton);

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
                //EndTurn();
                var packet = new EndTurnPacket { TeamColor = _myColor };

                SocketClient.Instance.SendDataPacket(packet);
            }
        };

        Add(EndTurnButton);

        BoardState startingBoardState = new BoardState();

        _gameBoard = new GameBoard(startingBoardState);

        //SetStartingBoard();

        Vector2Int ScreenMinusBoard = new Vector2Int(GameEnvironment.Screen) - _gameBoard.BoardSize * _gameBoard.TileSize;
        Vector2Int newBoardPosition = ScreenMinusBoard - new Vector2Int(ScreenMinusBoard.Y / 2, ScreenMinusBoard.Y / 4);
        _gameBoard.SetPosition(newBoardPosition);

        Add(_gameBoard);

        int unitArraySize = currentUnitAmount;

        turnOrderBar = new TurnOrderBar(new Vector2(newBoardPosition.X, 8));
        Add(turnOrderBar);

        turnTimeElapsed.Stop();

        _transparentSquare = new Rectangle(0, 0, 1000, 1000);
        _transparentSquareColor = new Color(0, 0, 0, 0.5f);
        _textureTransparentSquare = new Texture2D(GameEnvironment.instance.GraphicsDevice, 1, 1);
        _textureTransparentSquare.SetData(new[] { _transparentSquareColor });

        _noValidMoveTargetText = new TextGameObject("Fonts/SpriteFont", 1, "usernameLabel"); //placeHolder
        _noValidMoveTargetText.Position = new Vector2(GameEnvironment.Screen.X / 2, GameEnvironment.Screen.Y / 2);
        _noValidMoveTargetText.Color = Color.White;
        _noValidMoveTargetText.Text = "You can not move anywhere";

        _noValidAttackTargetText = new TextGameObject("Fonts/SpriteFont", 1, "usernameLabel"); //placeHolder
        _noValidAttackTargetText.Position = new Vector2(GameEnvironment.Screen.X / 2, GameEnvironment.Screen.Y / 2);
        _noValidAttackTargetText.Color = Color.White;
        _noValidAttackTargetText.Text = "You can not attack anything";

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
        _newTurnOrder = true;
        setSelectedUnit(0);
    }

    public void SetupGame(List<PlacedGamePieces2> placedPieces, BoardState boardState)
    {
        _placedGamePieces = placedPieces;
        _boardState = boardState;

        List<Unit> Units = new List<Unit>();

        Tower beginningTower = null;
        Tower secondTower = null;

        foreach (var placedPiece in _placedGamePieces)
        {
            if (placedPiece.IsTower)
            {

                Tower tower = new Tower(placedPiece.GridPosition, 15, 0, placedPiece.SpriteName);
                ColorAssignment(tower, placedPiece.Team);

                if (placedPiece.Team == TeamColor.Blue)
                {
                    beginningTower = tower;
                }

                else if (placedPiece.Team == TeamColor.Red)
                {
                    secondTower = tower;
                }
            }
            else
            {
                var Unit = new Unit(placedPiece.UnitType, placedPiece.GridPosition);
                ColorAssignment(Unit, placedPiece.Team);

<<<<<<< game/GameStates/GameState.cs
                if (placedPiece.Team == TeamColor.Blue)
                {
                    beginningUnits.Add(Unit);
                }
                else if (placedPiece.Team == TeamColor.Red)
                {
                    secondUnits.Add(Unit);
                }
=======
                Units.Add(unit);
>>>>>>> game/GameStates/GameState.cs
            }
        }

        BeginningPlayerUnits = Units.Where(x => x.TeamColor == TeamColor.Blue).ToArray();
        SecondPlayerUnits = Units.Where(x => x.TeamColor == TeamColor.Red).ToArray();

        if (allTowers == null || allTowers.Length != 2)
        {
            allTowers = new Tower[2];
        }

        allTowers[0] = beginningTower;
        allTowers[1] = secondTower;

        BoardState startingBoardState = new BoardState(Units.ToArray(), beginningTower, secondTower);
        _gameBoard.SetStartingBoardState(startingBoardState);

        List<Unit> turnList = new List<Unit>();

        // Add units of both players.
        foreach (var unit in BeginningPlayerUnits)
        {
            if (unit != null)
            {
                turnList.Add(unit);
            }
        }

        foreach (var unit in SecondPlayerUnits)
        {
            if (unit != null)
            {
                turnList.Add(unit);
            }
        }

        turnOrder = new Unit[turnList.Count];
        for (int i = 0; i < turnList.Count; i++)
        {
            turnOrder[i] = turnList[i];
        }

        _newTurnOrder = true;

        if (turnOrder.Length > 0)
        {
            //setSelectedUnit(0);
        }

        StartGame(_isBeginningPlayer);
    }


<<<<<<< game/GameStates/GameState.cs
=======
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
        _newTurnOrder = true;

        setSelectedUnit(0);
        turnTimeElapsed.Start();
    }
>>>>>>> game/GameStates/GameState.cs

    // private void SetStartingBoard()
    // {
    //     Tower beginningPlayerTower = new Tower(new Vector2Int(1, 1), 15, 0, "Images/Towers/BlueTower");
    //     Tower secondPlayerTower = new Tower(new Vector2Int(6, 6), 15, 0, "Images/Towers/RedTower");

    //     BeginningPlayerUnits[0] = new Unit(unitManager.Kamikaze, new Vector2Int(4, 1)); //testing for knight guy :D
    //     SecondPlayerUnits[0] = new Unit(unitManager.KnightGuy, new Vector2Int(5, 6));


    //     turnOrder[0] = BeginningPlayerUnits[0];
    //     turnOrder[1] = SecondPlayerUnits[0];

    //     allTowers[0] = beginningPlayerTower;
    //     allTowers[1] = secondPlayerTower;

    //     ColorAssignment(BeginningPlayerUnits, TeamColor.Blue);
    //     ColorAssignment(SecondPlayerUnits, TeamColor.Red);
    //     ColorAssignment(beginningPlayerTower, TeamColor.Blue);
    //     ColorAssignment(secondPlayerTower, TeamColor.Red);

    //     BoardState startingBoardState = new BoardState(turnOrder, beginningPlayerTower, secondPlayerTower);

    //     _gameBoard.SetStartingBoardState(startingBoardState);
    // }

    //* IGameLoopObject functions

    public override void Update(GameTime gameTime)
    {
        if (_newTurnOrder)
        {
            turnOrderBar.ClearEntries();
            turnOrderBar.AddEntries(turnOrder);
            _newTurnOrder = false;
        }

        base.Update(gameTime);
        if (turnTimeElapsed.ElapsedMilliseconds >= 120000) //12000 milliseconds = 2 minutes
        {
            EndTurn();
        }
        if (SpecialPacketHasArived)
        {
            OnSpecialPacketArival();
        }
        if (turnEndedSPECIALBRANCHDUPLICATE)
        {
            TurnEndUpdateDUPLICATE();
        }
    }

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
            if (turnState == TurnStates.UnitSpecial)
            {
                SpecialAbility();
            }
        }
        SetCurrentUnitStatsBox(inputHelper);
        SetCurrentTowerStatsBox(inputHelper);
    }

    public override void Reset()
    {
        //SetStartingBoard();
    }

    //* Draw functions

    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        base.Draw(gameTime, spriteBatch);
        DrawUI(spriteBatch);
        if (InfoBox != null && (turnState == TurnStates.OpponentsTurn || turnState == TurnStates.MyTurn))
        {
            InfoBox.Draw(gameTime, spriteBatch);
        }

        if (InfoBoxTower != null && (turnState == TurnStates.OpponentsTurn || turnState == TurnStates.MyTurn))
        {
            InfoBoxTower.Draw(gameTime, spriteBatch);
        }

        if (turnState == TurnStates.UnitAttacking && _noValidAttackTarget)
        {
            spriteBatch.Draw(_textureTransparentSquare, _transparentSquare, _transparentSquareColor);
            // _noValidAttackTargetText.Draw(gameTime, spriteBatch);
            spriteBatch.DrawString(spriteFont, "You can not attack anything", new Vector2(GameEnvironment.Screen.X / 2 - 100, GameEnvironment.Screen.Y / 2), Color.White, 0f, new Vector2(0, 0), new Vector2(2, 2), 0, 1f);
        }

        if (turnState == TurnStates.UnitMoving && _noValidMoveTarget)
        {
            spriteBatch.Draw(_textureTransparentSquare, _transparentSquare, _transparentSquareColor);
            //_noValidMoveTargetText.Draw(gameTime, spriteBatch);
            spriteBatch.DrawString(spriteFont, "You can not move anywhere", new Vector2(GameEnvironment.Screen.X / 2 - 100, GameEnvironment.Screen.Y / 2), Color.White, 0f, new Vector2(0, 0), new Vector2(2, 2), 0, 1f);
        }
        //Half of turn time has passed warning
        if (turnTimeElapsed.ElapsedMilliseconds >= 60000 && turnTimeElapsed.ElapsedMilliseconds <= 70000) //after 1 min for 10 seconds long
        {
            if (turnState == TurnStates.OpponentsTurn)
            {
                spriteBatch.DrawString(spriteFont, "Your opponent has 1 minute", new Vector2(50, 50), Color.Red, 0f, new Vector2(0, 0), new Vector2(2, 2), 0, 1f);
                spriteBatch.DrawString(spriteFont, "before their turn ends", new Vector2(75, 80), Color.Red, 0f, new Vector2(0, 0), new Vector2(2, 2), 0, 1f);
            }
            else
            {
                spriteBatch.DrawString(spriteFont, "You have 1 minute", new Vector2(75, 50), Color.Red, 0f, new Vector2(0, 0), new Vector2(2, 2), 0, 1f);
                spriteBatch.DrawString(spriteFont, "before your turn ends", new Vector2(50, 80), Color.Red, 0f, new Vector2(0, 0), new Vector2(2, 2), 0, 1f);
            }

            //10 seconds of turn time left countdown
        }
        if (turnTimeElapsed.ElapsedMilliseconds >= 109000) //is 11 seconds left but shows 10 sec left (starting at 10 seconds left would start the counter at 9)
        {
            string text = "" + TurnEndCountDownLast10Seconds(turnTimeElapsed.ElapsedMilliseconds, 120000);
            spriteBatch.DrawString(spriteFont, text, new Vector2(70, 262), Color.Red, 0f, new Vector2(0, 0), new Vector2(3, 3), 0, 1f);

        }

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

        if (turnState == TurnStates.UnitSpecial)
        {
            foreach (Rectangle tile in _specialTiles)
            {
                spriteBatch.Draw(MoveableTilesOverlay, tile, Color.Yellow); //Does not have its own overlay texture
            }
        }
    }

    //*Movement functions

    public bool MoveUnit()
    {
        for (var i = 0; i < currentUnitAmount; i++)
        {
            if (turnOrder[i].Position.Equals(mouseGridPos))
            {
                turnState = TurnStates.MyTurn;
                return false;
            }
        }

        for (var i = 0; i < 2; i++)
        {
            Console.Write("I exits" + allTowers[i].TowerMaxHP);
            if (allTowers[i].GridPosition.Equals(mouseGridPos))
            {
                turnState = TurnStates.MyTurn;
                return false;
            }
        }
        if (turnOrder[_selectedUnit].CheckIfMovementTargetIsValid(mouseGridPos))
        {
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
            turnState = TurnStates.MyTurn;
            return true;
        }
        turnState = TurnStates.MyTurn;
        return false;
    }

    private void HandleMovementData(MovementData movementData)
    {
        Vector2Int newPosition = new Vector2Int(movementData.X, movementData.Y);
        turnOrder[movementData.UnitId].Move(newPosition);
        //turnState = TurnStates.MyTurn;
        moveUsedThisTurn = true;
        UpdateSelectedUnitRectangle();
        SetReachableTiles();
        SetAttackableTiles();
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
                if (turnOrder[_selectedUnit].CheckIfAttackTargetIsValid(turnOrder[i]))
                {
                    SocketClient.Instance.SendDataPacket(new AttackPacket()
                    {
                        GameData = new GameData()
                        {
                            RoomId = SocketClient.Instance.RoomId,
                            IsBeginningPlayer = _isBeginningPlayer
                        },
                        AttackingUnitId = _selectedUnit,
                        X = mouseGridPos.X,
                        Y = mouseGridPos.Y
                    });

                    Console.Write("Enemy hit");
                    turnState = TurnStates.MyTurn;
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
            if (mouseGridPos.Equals(allTowers[i].GridPosition))
            {
                if (turnOrder[_selectedUnit].CheckIfAttackTargetIsValid(allTowers[i]))
                {
                    SocketClient.Instance.SendDataPacket(new AttackPacket()
                    {
                        GameData = new GameData()
                        {
                            RoomId = SocketClient.Instance.RoomId,
                            IsBeginningPlayer = _isBeginningPlayer
                        },
                        AttackingUnitId = _selectedUnit,
                        X = mouseGridPos.X,
                        Y = mouseGridPos.Y
                    });

                    Console.Write("Tower hit" + allTowers[i].TowerCurrentHP);
                    turnState = TurnStates.MyTurn;
                    return true;
                }
            }
        }
        turnState = TurnStates.MyTurn;
        //setSelectedUnit(currentTurnInCycle); I dont think it should preform this here...
        return false;
    }

    public void SpecialAbility() //only selects 1 target
    {
        Console.Write("attempting ability use");

        List<Vector2Int> targetList = new List<Vector2Int>();
        targetList.Add(mouseGridPos);
        var targetArray = targetList.ToArray();

        SpecialActionInput specialActionInput = new SpecialActionInput(_selectedUnit, targetArray, _gameBoard.BoardState);

        if (turnOrder[_selectedUnit].UnitType.SpecialAction.validTarget(specialActionInput))
        {
            SocketClient.Instance.SendDataPacket(new SpecialAbilityPacket()
            {
                GameData = new GameData()
                {
                    RoomId = SocketClient.Instance.RoomId,
                    IsBeginningPlayer = _isBeginningPlayer
                },
                AbilityUserID = _selectedUnit,
                Targets = targetArray
            });
            Console.Write("Ability used");
            return;
        }
        turnState = TurnStates.MyTurn;
    }

    public void EndAttackAction()
    {
        //turnState = TurnStates.MyTurn;
        actionUsedThisTurn = true;
    }

    //* Turn Order functions

    private bool setSelectedUnit(int unitToSelect)
    {
        Console.WriteLine("trying to select unit: " + unitToSelect);
        if (unitToSelect < 0 || unitToSelect >= turnOrder.Length)
        {
            return false;
        }

        _selectedUnit = unitToSelect;

        UpdateSelectedUnitRectangle();

        SetReachableTiles();
        SetAttackableTiles();
        SetSpecialAbilityTiles();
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

         Console.WriteLine(turnOrder[unitToSelect].TeamColor);
        Console.WriteLine(_myColor);
        Console.WriteLine(turnState);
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
            if (tile.X < 0 || tile.X >= _gameBoard.BoardSize.X || tile.Y < 0 || tile.Y >= _gameBoard.BoardSize.Y)
            {
                continue;
            }

            Vector2Int tileScreenPosition = _gameBoard.GridPositionToScreenPosition(tile);
            Rectangle tileRectangle = new Rectangle(tileScreenPosition.X, tileScreenPosition.Y, MoveableTilesOverlay.Width, MoveableTilesOverlay.Height);
            moveableTiles.Add(tileRectangle);
        }
        _moveableTiles = moveableTiles.ToArray();

        if (_moveableTiles.Length == 0) //No tiles that can be moved to
        {
            _noValidMoveTarget = true;
        }
        else
        {
            _noValidMoveTarget = false;
        }

    }

    private void SetAttackableTiles()
    {
        Vector2Int[] reachableTiles = _gameBoard.GetAttackableSquares(turnOrder[_selectedUnit].Position, turnOrder[_selectedUnit].UnitType.AttackRange, _isBeginningPlayer ? TeamColor.Blue : TeamColor.Red);
        List<Rectangle> attackableTiles = new List<Rectangle>();
        foreach (Vector2Int tile in reachableTiles)
        {
            if (turnOrder[_selectedUnit].Position.Equals(tile))
            {
                continue;
            }
            if (tile.X < 0 || tile.X >= _gameBoard.BoardSize.X || tile.Y < 0 || tile.Y >= _gameBoard.BoardSize.Y)
            {
                continue;
            }

            Vector2Int tileScreenPosition = _gameBoard.GridPositionToScreenPosition(tile);
            Rectangle tileRectangle = new Rectangle(tileScreenPosition.X, tileScreenPosition.Y, MoveableTilesOverlay.Width, MoveableTilesOverlay.Height);
            attackableTiles.Add(tileRectangle);
        }
        _attackableTiles = attackableTiles.ToArray();

        if (_attackableTiles.Length == 0) //No tiles that can be attacked
        {
            _noValidAttackTarget = true;
        }
        else
        {
            _noValidAttackTarget = false;
        }
    }

    private void SetSpecialAbilityTiles()
    {
        List<Rectangle> TilesToDraw = new List<Rectangle>();
        List<Vector2Int> TargetList = new List<Vector2Int>();
        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                Vector2Int gridPosition = new Vector2Int(x, y);
                TargetList.Add(gridPosition);
            }
        }

        var TargetArray = TargetList.ToArray();
        foreach (Vector2Int tile in TargetArray)
        {
            var singleTile = new Vector2Int[1];
            singleTile[0] = tile;
            SpecialActionInput specialActionInput = new SpecialActionInput(_selectedUnit, singleTile, _gameBoard.BoardState);
            if (turnOrder[_selectedUnit].UnitType.SpecialAction.validTarget(specialActionInput))
            {
                Vector2Int tileScreenPosition = _gameBoard.GridPositionToScreenPosition(tile);
                Rectangle tileRectangle = new Rectangle(tileScreenPosition.X, tileScreenPosition.Y, MoveableTilesOverlay.Width, MoveableTilesOverlay.Height);
                TilesToDraw.Add(tileRectangle);
            }
        }
        _specialTiles = TilesToDraw.ToArray();
    }


    public void ColorAssignment(Unit[] targetUnitArray, TeamColor teamColor)
    {
        for (var i = 0; i < targetUnitArray.Length; i++) //1 should be 3, but right now we are testing with 2 units on the board
        {
            targetUnitArray[i].TeamColor = teamColor;
        }
    }

    public void ColorAssignment(Unit targetUnit, TeamColor teamColor)
    {
        targetUnit.TeamColor = teamColor;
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
        turnTimeElapsed.Restart();

        List<Unit> allUnitsList = new List<Unit>();
        allUnitsList.AddRange(BeginningPlayerUnits);
        allUnitsList.AddRange(SecondPlayerUnits);
        Unit[] allUnits = allUnitsList.Where(u => u != null).ToArray();
        CheckWinConditions(allUnits, allTowers[1], allTowers[0], allUnits[_selectedUnit].TeamColor);
        turnEndedSPECIALBRANCHDUPLICATE = true;

        NextTurn();
    }

    private void TurnEndUpdateDUPLICATE()
    {
        turnEndedSPECIALBRANCHDUPLICATE = false;
        foreach (var unit in turnOrder)
        {
            unit.StatusDurationManaging();
        }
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
        turnOrderBar.SelectEntry(currentTurnInCycle); //Updates the turnOrderBar to show the current unit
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

    public void HandleAttackData(AttackPacket attackData)
    {
        Vector2Int TargetPosition = new Vector2Int(attackData.X, attackData.Y);
        PreformAttack(TargetPosition, attackData);
        SetReachableTiles();
        SetAttackableTiles();
        EndAttackAction();
    }

    public void HandleSpecialAbilityData(SpecialAbilityPacket specialAbilityPacket)
    {
        Console.Write("HANDLING HAS BEEN REACHED");
        SpecialPacketHasArived = true;
        specialActionInputFromPacket = new SpecialActionInput(specialAbilityPacket.AbilityUserID, specialAbilityPacket.Targets, _gameBoard.BoardState);
    }

    public void OnSpecialPacketArival()
    {
        turnOrder[specialActionInputFromPacket.AbilityUserID].UnitType.SpecialAction.action(specialActionInputFromPacket);
        turnOrder[specialActionInputFromPacket.AbilityUserID].UnitType.SpecialActionMaxUses--;
        specialActionInputFromPacket = null;
        SpecialPacketHasArived = false;
        EndAttackAction();
    }

    public void HandleEndTurnData(EndTurnPacket endTurnData)
    {
        turnState = TurnStates.MyTurn;
        EndTurn();

        //Console.WriteLine($"Opponent ended their turn. It's now {endTurnData.TeamColor}'s turn.");
    }
    public void PreformAttack(Vector2Int TargetPosition, AttackPacket attackData)
    {
        for (var i = 0; i < currentUnitAmount; i++) //Checks for a target(unit)
        {
            if (TargetPosition.Equals(turnOrder[i].Position)) //If the unit is the target
            {
                turnOrder[attackData.AttackingUnitId].Attack(turnOrder[i]);
                return;
            }
        }

        for (var i = 0; i < 2; i++) //Checks for a target(Tower)
        {
            if (TargetPosition.Equals(allTowers[i].GridPosition)) //If the tower is the target
            {
                turnOrder[attackData.AttackingUnitId].Attack(allTowers[i]);
                return;
            }
        }
    }

    public void OnTimedEvent(Object source, ElapsedEventArgs e)
    {
        //EndTurn();
    }
    public bool CheckWinConditions(Unit[] allUnits, Tower opponentTower, Tower myTower, TeamColor playerTeam)
    {
        if (opponentTower == null)
        {
            Console.WriteLine("CheckWinconditions: opponentTower is null!");
            return false;
        }
        if (myTower == null)
        {
            Console.WriteLine("CheckWinconditions: opponentTower is null!");
            return false;
        }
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
        // bool lastActionWasKamikaze = false;

        if (/*lastActionWasKamikaze &&*/ !redHasUnits && !blueHasUnits)
        {
            GameEnvironment.GameStateManager.SwitchTo(GameStateManager.DRAW_SCREEN);
        }
        return false;
    }

    public void SetCurrentUnitStatsBox(InputHelper inputHelper)
    {
        for (var i = 0; i < turnOrder.Length; i++)
        {
            if (mouseGridPos.Equals(turnOrder[i].Position))
            {
                var screenMinusBoard = new Vector2Int(GameEnvironment.Screen) - _gameBoard.BoardSize * _gameBoard.TileSize;
                Vector2 pos = (screenMinusBoard - new Vector2Int(screenMinusBoard.Y / 2, screenMinusBoard.Y / 4) + new Vector2Int(turnOrder[i].Position.X * 52, turnOrder[i].Position.Y * 52)).ToVector2(); //52 is tileSize
                InfoBox = new UnitInfoBox
                (
                    turnOrder[i].CurrentHealth,
                    turnOrder[i].UnitType.MaxHealth,
                    turnOrder[i].UnitType.Damage,
                    turnOrder[i].UnitType.Defense,
                    turnOrder[i].SpecialActionUsesLeft,
                    pos
                );
                return;
            }
        }
        InfoBox = null;
    }

    public void SetCurrentTowerStatsBox(InputHelper inputHelper)
    {
        for (var i = 0; i < allTowers.Length; i++)
        {
            if (mouseGridPos.Equals(allTowers[i].Position))
            {
                var screenMinusBoard = new Vector2Int(GameEnvironment.Screen) - _gameBoard.BoardSize * _gameBoard.TileSize;
                Vector2 pos = (screenMinusBoard - new Vector2Int(screenMinusBoard.Y / 2, screenMinusBoard.Y / 4) + new Vector2Int(turnOrder[i].Position.X * 52, turnOrder[i].Position.Y * 52)).ToVector2(); //52 is tileSize
                InfoBoxTower = new TowerInfoBox
                (
                    allTowers[i].TowerCurrentHP,
                    allTowers[i].TowerMaxHP,
                    pos
                );
                return;
            }
        }
    }

    private int TurnEndCountDownLast10Seconds(long seconds, long maxTime)
    {
        return (int)((maxTime - seconds) / 1000);
    }

}
