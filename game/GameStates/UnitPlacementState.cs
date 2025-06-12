using System;
using System.Collections.Generic;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Board;
using Blok3Game.Engine;
using Blok3Game.Units;
using Microsoft.Xna.Framework.Graphics;
using Blok3Game.Engine.Helpers;
using Microsoft.Xna.Framework;
using Blok3Game.Engine.UI;
using Blok3Game.Engine.SocketIOClient;
using Blok3Game.Engine.JSON;

namespace Blok3Game.GameStates
{
	public class UnitPlacementState : GameObjectList
	{
		// variabelen
		private TeamColor _teamColor;
		private GameBoard _gameBoard;
		private BoardState _boardState;
		private List<SpriteGameObject> _moveObjectsToPlace;
		private SpriteGameObject _selectedObject;
		private Button _continueButton;
		private bool _clickedButton = false;
		private UnitManager _unitManager;
		private List<UnitType> _selectedUnits;
		private SpriteGameObject _unitplacementTitle;
		private Texture2D _tileOverlayTexture;
		private Dictionary<Vector2Int, SpriteGameObject> _placedObjects = new Dictionary<Vector2Int, SpriteGameObject>();
		private List<PlacedGamePieces> _placedGamePieces = new List<PlacedGamePieces>();
		private List<PlacedGamePieces> _placedGamePiecesSelf = new List<PlacedGamePieces>();
		private List<PlacedGamePieces2> _placedGamePieces2 = new List<PlacedGamePieces2>();
		private List<PlacedGamePieces2> _piecesToTransfer = new List<PlacedGamePieces2>();
		private bool _towerPlaced = false;
		private Vector2Int _towerPosition;
		public bool _isBeginningPlayer;
		private bool _playerOneReady = false;
		private bool _playerTwoReady = false;

		public UnitPlacementState(GameBoard gameBoard, TeamColor teamColor, List<UnitType> selectedUnits, BoardState boardState) : base()
		{
			// constructor
			_gameBoard = gameBoard;
			_teamColor = teamColor;
			_boardState = boardState;

			_moveObjectsToPlace = new List<SpriteGameObject>();

			_selectedUnits = selectedUnits;

			_unitManager = new UnitManager();
			_selectedObject = null;

			_tileOverlayTexture = GameEnvironment.instance.Content.Load<Texture2D>("Images/Tiles/tileOverlayMovement");


			// TODO: add new title image for unitplacement.
			_unitplacementTitle = new SpriteGameObject("Images/UI/Title_PlacementScreen", 0, "UnitPlacementScreen");
			_unitplacementTitle.Scale = 0.4f;
			_unitplacementTitle.Origin = new Vector2(_unitplacementTitle.Width / 2, _unitplacementTitle.Height / 2);
			_unitplacementTitle.Position = new Vector2(GameEnvironment.Screen.X / 6 - 150, 120);
			Add(_unitplacementTitle);

			// place units + tower next to board
			int startX = GameEnvironment.Screen.X / 2 - 350;
			int startY = GameEnvironment.Screen.Y / 2 + 150;
			int spaceBetweenUnits = 100;

			//CreateSpriteFrame(startX, startY, spaceBetweenUnits);

			// check if you can make a tower or unit
			// PlaceTower(new Vector2Int(1, 0), TeamColor.Blue);   // Blauwe toren linksboven

			// PlaceUnit(new Vector2Int(0, 0), _unitManager.Yeti, TeamColor.Red);
			// PlaceUnit(new Vector2Int(1, 0), _unitManager.KnightGuy, TeamColor.Red);
			// PlaceUnit(new Vector2Int(2, 0), _unitManager.Kamikaze, TeamColor.Red);

			// subscribed so you can receive ready status.
			SocketClient.Instance.SubscribeToDataPacket<UnitPlacementPakket>(HandleCreateUnit);
			SocketClient.Instance.SubscribeToDataPacket<TowerPlacementPakket>(HandleCreateTower);
			SocketClient.Instance.SubscribeToDataPacket<PlayerIsReadyPakket>(HandleReadyPlayer);
		}

		public override void Update(GameTime gameTime)
		{
			base.Update(gameTime);
			if (_playerOneReady && _playerTwoReady)
			{
				Convert();
				var gameState = (GameState)GameEnvironment.GameStateManager.GetGameState(GameStateManager.GAME_STATE);
				gameState.IsBeginningPlayer = _isBeginningPlayer;
				gameState.SetupGame(_piecesToTransfer, _boardState);
				_playerOneReady = false;
				GameEnvironment.GameStateManager.SwitchTo(GameStateManager.GAME_STATE);
			}
		}

		private void PlaceUnit(Vector2Int gridPosition, UnitType unitType, TeamColor team)
		{

			_placedGamePiecesSelf.Add(new PlacedGamePieces
			{
				SpriteName = GetColorSprite(team, unitType),
				GridPosition = gridPosition,
				IsTower = false,
				UnitType = unitType.ID,
				Team = team
				//Make packet here
			});
		}

		private void PlaceTower(Vector2Int towerPosition, TeamColor team)
		{
			string towerSprite;

			if (team == TeamColor.Blue)
			{
				towerSprite = "Images/Towers/BlueTower";
			}
			else
			{
				towerSprite = "Images/Towers/RedTower";
			}
			_placedGamePiecesSelf.Add(new PlacedGamePieces
			{
				SpriteName = towerSprite,
				GridPosition = towerPosition,
				IsTower = true,
				//UnitType = 1,
				Team = team
			});

			_towerPlaced = true;
			_towerPosition = towerPosition;
		}

		// check if all pieces(3 chosen Units + tower) are placed in placementState
		public void CheckIfGoToNextState()
		{
			if (_moveObjectsToPlace.Count == 0 && _towerPlaced)
			{
				if (_continueButton == null)
				{
					_continueButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 300, GameEnvironment.Screen.Y / 2), 1f, "MenuButton");
					_continueButton.Text = "Continue";
					_continueButton.Clicked += (sender) =>
					{
						if (_clickedButton)
						{
							return;
						}
						_clickedButton = true;
						// if continue button, than the placed units + tower will send the ready and placing status to server.
						var tower = _placedGamePiecesSelf.Find(piece => piece.IsTower);

						SocketClient.Instance.SendDataPacket(new TowerPlacementPakket()
						{

							GameData = new GameData()
							{
								RoomId = SocketClient.Instance.RoomId,
								IsBeginningPlayer = _isBeginningPlayer
							},
							Tower = tower
						});
						var units = _placedGamePiecesSelf.FindAll(peice => !peice.IsTower);

						SocketClient.Instance.SendDataPacket(new UnitPlacementPakket()
						{
							GameData = new GameData()
							{
								RoomId = SocketClient.Instance.RoomId,
								IsBeginningPlayer = _isBeginningPlayer
							},
							Units = units
						});

						SocketClient.Instance.SendDataPacket(new PlayerIsReadyPakket()
						{
							GameData = new GameData()
							{
								RoomId = SocketClient.Instance.RoomId,
								IsBeginningPlayer = _isBeginningPlayer
							},
							IsBeginningPlayer = _isBeginningPlayer
						});

						//Instead of go to gamestate, send a packet to check if both players are ready
						//var gameState = (GameState)GameEnvironment.GameStateManager.GetGameState(GameStateManager.GAME_STATE);
						//gameState.SetupGame(_placedGamePieces, _boardState);
						//GameEnvironment.GameStateManager.SwitchTo(GameStateManager.GAME_STATE);
					};
					Add(_continueButton);
				}
			}
		}
		// Can't place mulitple objects at same position/ tile.
		public bool CheckIfNotAtSameTile(Vector2Int gridPos)
		{
			return _placedObjects.ContainsKey(gridPos);
		}

		// check were you can place the pieces, depends which teamcolor you have.
		public bool PlacementCheck(Vector2Int gridpos)
		{
			if (_teamColor == TeamColor.Blue)
			{
				return gridpos.Y == 0 || gridpos.Y == 1;

			}
			else if (_teamColor == TeamColor.Red)
			{
				return gridpos.Y == 6 || gridpos.Y == 7;

			}
			return false;
		}


		public override void HandleInput(InputHelper inputHelper)
		{
			base.HandleInput(inputHelper);

			// select unit or tower to see where you can place these on the gridboard?
			if (inputHelper.MouseLeftButtonPressed)
			{

				foreach (var unit in _moveObjectsToPlace)
				{
					{
						if (unit.BoundingBox.Contains(inputHelper.MousePosition))
						{
							_selectedObject = unit;
							Console.WriteLine("Objects zijn geselecteerd!");
							break;
						}
					}
				}
			}

			if (inputHelper.MouseLeftButtonReleased && _selectedObject != null)
			{
				// Gridposition to screenposition, and place object.
				Vector2Int gridPos = _gameBoard.ScreenPositionToGridPosition(inputHelper.MousePosition);

				// check if unit can placed on this spot/ tile.
				if (gridPos.X >= 0 && gridPos.Y >= 0 &&
					gridPos.X < _gameBoard.BoardSize.X &&
					gridPos.Y < _gameBoard.BoardSize.Y &&
					PlacementCheck(gridPos) && !CheckIfNotAtSameTile(gridPos))
				{
					Vector2Int screenPos = _gameBoard.GridPositionToScreenPosition(gridPos);
					Vector2 placePosition = new Vector2(
					screenPos.X + _gameBoard.TileSize / 2f
					, screenPos.Y + _gameBoard.TileSize / 2f);

					// this is visual, so you see wher you placed the piece.
					_selectedObject.Position = placePosition;
					// add tower or units to dictionary.
					_placedObjects.Add(gridPos, _selectedObject);

					// check if selectedObject is tower or unit, if so calls PLaceTower.
					if (_selectedObject.SpriteName != null && _selectedObject.SpriteName != "" && _selectedObject.SpriteName.Contains("Tower"))
					{
						PlaceTower(gridPos, _teamColor);
					}
					else
					{
						foreach (var unitType in _selectedUnits)
						{
							if (GetColorSprite(_teamColor, unitType) == _selectedObject.SpriteName)
							{
								PlaceUnit(gridPos, unitType, _teamColor);
								break;
							}
						}
					}
					_moveObjectsToPlace.Remove(_selectedObject);
					_selectedObject = null;
					// check if all pieces are placed + go to next state.
					CheckIfGoToNextState();
				}
			}
		}
		// draws gameboard + when unit is selected it show te placement options.
		public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
		{
			_gameBoard.SetPosition(new Vector2Int(500, 75));
			_gameBoard.Draw(gameTime, spriteBatch);

			base.Draw(gameTime, spriteBatch);

			if (_selectedObject != null)
			{
				for (int y = 0; y < _gameBoard.BoardSize.Y; y++)
				{
					for (int x = 0; x < _gameBoard.BoardSize.X; x++)
					{
						if (PlacementCheck(new Vector2Int(x, y)) && _selectedObject != null)
						{
							Vector2Int posInt = _gameBoard.GridPositionToScreenPosition(new Vector2Int(x, y));
							Rectangle rect = new Rectangle(posInt.X, posInt.Y, _gameBoard.TileSize, _gameBoard.TileSize);

							spriteBatch.Draw(_tileOverlayTexture, rect, Color.White * 1f);
						}
					}
				}
			}
		}
		// gives the right color to sprite depend on teamcolor
		private string GetColorSprite(TeamColor team, UnitType unitType)
		{
			if (unitType.RedSprite == null || team == TeamColor.Blue)
			{
				return unitType.BlueSprite;
			}
			return unitType.RedSprite;
		}
		//  Adds units to gameboard after receiving unitplacementpakket
		private void HandleCreateUnit(UnitPlacementPakket data)
		{
			//TODO: Create piece here
			foreach (var unit in data.Units)
			{
				var unitType = GetType(unit.UnitType);
				//string unitSprite = GetColorSprite(unit.Team, unitType);
				//SpriteGameObject unitObject = new SpriteGameObject(unitSprite);
				Vector2Int screenPos = _gameBoard.GridPositionToScreenPosition(unit.GridPosition);
				//unitObject.Position = new Vector2(screenPos.X + _gameBoard.TileSize / 2f, screenPos.Y + _gameBoard.TileSize / 2f);
				//unitObject.Origin = new Vector2(unitObject.Width / 2, unitObject.Height / 2);
				//unitObject.Scale = 1f;
				_placedGamePieces.Add(unit);
				//Add(unitObject);
			}
		}
		//  Adds tower to gameboard after receiving towerplacementpakket
		private void HandleCreateTower(TowerPlacementPakket data)
		{
			//string towerSprite;
			Console.WriteLine("Check if tower is received");
			//if (data.Tower.Team == TeamColor.Blue)
			//{
			//	towerSprite = "Images/Towers/BlueTower";
			//}
			//else
			//{
			//	towerSprite = "Images/Towers/RedTower";
			//}
			//SpriteGameObject tower = new SpriteGameObject(towerSprite);
			Vector2Int posInt = _gameBoard.GridPositionToScreenPosition(data.Tower.GridPosition);
			//tower.Position = new Vector2(posInt.X + _gameBoard.TileSize / 2f, posInt.Y + _gameBoard.TileSize / 2f);
			//tower.Origin = new Vector2(tower.Width / 2, tower.Height / 2);
			//tower.Scale = 1f;

			_placedGamePieces.Add(data.Tower);
			//Add(tower);
		}

		// checks witch player is ready or done with placing
		private void HandleReadyPlayer(PlayerIsReadyPakket data)
		{
			if (data.IsBeginningPlayer)
			{
				_playerOneReady = true;
				Console.Write("Player 1 ready");
			}
			else
			{
				_playerTwoReady = true;
				Console.Write("Player 2 ready");
			}
		}

		public void SetTeamColor()
		{
			if (_isBeginningPlayer)
			{
				_teamColor = TeamColor.Blue;
			}
			else
			{
				_teamColor = TeamColor.Red;
			}

			int startX = GameEnvironment.Screen.X / 2 - 350;
			int startY = GameEnvironment.Screen.Y / 2 + 150;
			int spaceBetweenUnits = 100;
			CreateSpriteFrame(startX, startY, spaceBetweenUnits);
		}

		private void CreateSpriteFrame(int startX, int startY, int spaceBetweenUnits)
		{
			foreach (var unit in _selectedUnits)
			{
				SpriteGameObject frame = new SpriteGameObject("Images/UI/UnitButtons/UnitFrame");
				frame.Position = new Vector2(startX, startY);
				frame.Origin = new Vector2(frame.Width / 2, frame.Height / 2);
				frame.Scale = 0.7f;
				Add(frame);
				if (unit == null)
				{
					Console.WriteLine("Unit is null");
				}

				SpriteGameObject unitSprite = new SpriteGameObject(GetColorSprite(_teamColor, unit));
				unitSprite.SpriteName = GetColorSprite(_teamColor, unit);
				unitSprite.Scale = 1f;
				unitSprite.Origin = new Vector2(unitSprite.Width / 2, unitSprite.Height / 2);
				unitSprite.Position = new Vector2(startX, startY);
				_moveObjectsToPlace.Add(unitSprite);
				Add(unitSprite);
				startX += spaceBetweenUnits;
			}
			CreateSpriteFrameTower(startX, startY);
		}

		private void CreateSpriteFrameTower(int startX, int startY)
		{
			SpriteGameObject towerFrame = new SpriteGameObject("Images/UI/UnitButtons/UnitFrame");
			towerFrame.Position = new Vector2(startX, startY);
			towerFrame.Origin = new Vector2(towerFrame.Width / 2, towerFrame.Height / 2);
			towerFrame.Scale = 0.7f;
			Add(towerFrame);

			// string is empty, after right teamcolor it gets the right sprite.
			var towerSpriteString = "";
			if (_teamColor == TeamColor.Red)
			{
				towerSpriteString = "Images/Towers/RedTower";
			}
			else
			{
				towerSpriteString = "Images/Towers/BlueTower";
			}
			SpriteGameObject towerSprite = new SpriteGameObject(towerSpriteString);
			towerSprite.SpriteName = towerSpriteString;
			towerSprite.Position = new Vector2(startX, startY);
			towerSprite.Origin = new Vector2(towerSprite.Width / 2, towerSprite.Height / 2);
			towerSprite.Scale = 1f;
			_moveObjectsToPlace.Add(towerSprite);
			Add(towerSprite);
		}

		private UnitType GetType(int i)
		{
			switch (i)
			{
				case 1:
					return _unitManager.Kamikaze;
				case 2:
					return _unitManager.FireFoot;
				case 3:
					return _unitManager.Assasin;
				case 4:
					return _unitManager.Banshee;
				case 5:
					return _unitManager.Golem;
				case 6:
					return _unitManager.Yeti;
				case 7:
					return _unitManager.KnightGuy;
				case 8:
					return _unitManager.TileInterupter;
				case 9:
					return _unitManager.Wizard;
				case 10:
					return _unitManager.GreekGod;
			}
			return null;
		}

		private void Convert()
		{
			foreach (var item in _placedGamePieces) //convert to _placedGamePieces2 list _piecesToTransfer
			{
				var transferPiece = new PlacedGamePieces2();
				transferPiece.SpriteName = item.SpriteName;
				transferPiece.GridPosition = item.GridPosition;
				transferPiece.IsTower = item.IsTower;
				transferPiece.UnitType = GetType(item.UnitType);
				transferPiece.Team = item.Team;
				_piecesToTransfer.Add(transferPiece);
			}
		}
	}

}
