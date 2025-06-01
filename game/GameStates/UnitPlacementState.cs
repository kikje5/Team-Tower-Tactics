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
using System.Runtime.CompilerServices;

namespace Blok3Game.GameStates
{
	public class UnitPlacementState : GameObjectList
	{
		// variabelen
		private TeamColor _teamColor;
		private GameBoard _gameBoard;
		private List<SpriteGameObject> _moveObjectsToPlace;
		private SpriteGameObject _selectedObject;
		private Tower _myTower;
		private Button _continueButton;
		private UnitManager _unitManager;
		private List<UnitType> _selectedUnits;
		private SpriteGameObject _unitplacementTitle;
		private Dictionary<Vector2Int, SpriteGameObject> _placedObjects = new Dictionary<Vector2Int, SpriteGameObject>();

		public UnitPlacementState(GameBoard gameBoard, TeamColor teamColor, List<UnitType> selectedUnits) : base()
		{
			// constructor
			_gameBoard = gameBoard;
			_teamColor = teamColor;
			_moveObjectsToPlace = new List<SpriteGameObject>();

			_selectedUnits = selectedUnits;

			_unitManager = new UnitManager();
			_selectedObject = null;


			// TODO: add new title image for unitplacement.
			_unitplacementTitle = new SpriteGameObject("Images/UI/Selection_Title", 0, "UnitSelectionTitle");
			_unitplacementTitle.Scale = 0.2f;
			_unitplacementTitle.Origin = new Vector2(_unitplacementTitle.Width / 2, _unitplacementTitle.Height / 2);
			_unitplacementTitle.Position = new Vector2(GameEnvironment.Screen.X / 6 - 125, 30);
			Add(_unitplacementTitle);

			// tijdelijke plaats waar je de units ziet, die je gekozen heb naast het board
			int startX = GameEnvironment.Screen.X / 2 - 350;
			int startY = GameEnvironment.Screen.Y / 2 + 150;
			int spaceBetweenUnits = 100;

			foreach (var unit in _selectedUnits)
			{
				SpriteGameObject frame = new SpriteGameObject("Images/UI/UnitButtons/UnitFrame");
				frame.Position = new Vector2(startX, startY);
				frame.Origin = new Vector2(frame.Width / 2, frame.Height / 2);
				frame.Scale = 0.7f;
				Add(frame);

				SpriteGameObject unitSprite = new SpriteGameObject(unit.Sprite);
				unitSprite.Scale = 1f;
				unitSprite.Origin = new Vector2(unitSprite.Width / 2, unitSprite.Height / 2);
				unitSprite.Position = new Vector2(startX, startY);
				_moveObjectsToPlace.Add(unitSprite);
				Add(unitSprite);
				startX += spaceBetweenUnits;
			}

			// add frame for tower
			SpriteGameObject towerFrame = new SpriteGameObject("Images/UI/UnitButtons/UnitFrame");
			towerFrame.Position = new Vector2(startX, startY);
			towerFrame.Origin = new Vector2(towerFrame.Width / 2, towerFrame.Height / 2);
			towerFrame.Scale = 0.7f;
			Add(towerFrame);

			SpriteGameObject towerSprite = new SpriteGameObject("Images/Towers/BlueTower");
			towerSprite.Position = new Vector2(startX, startY);
			towerSprite.Origin = new Vector2(towerSprite.Width / 2, towerSprite.Height / 2);
			towerSprite.Scale = 1f;
			_moveObjectsToPlace.Add(towerSprite);
			Add(towerSprite);
		}

		// check if all pieces(3 chosen Units + tower) are placed in placementState
		public void CheckIfGoToNextState()
		{
			if (_moveObjectsToPlace.Count == 0 & _continueButton == null)
			{
				// add button to confirm if all units + towers are placed, when true, button pressed will start game.
				// when go to next state, it needs to give the positions of the units + tower on the grid.
				_continueButton = new Button(new Vector2(GameEnvironment.Screen.X / 2 - 300, GameEnvironment.Screen.Y / 2), 1f, "MenuButton");
				_continueButton.Text = "Continue";
				_continueButton.Clicked += (sender) =>
				{

					GameEnvironment.GameStateManager.SwitchTo(GameStateManager.GAME_STATE);
				};
				// _continueButton.Disabled = true;
				Add(_continueButton);
			}
		}

		// hier ga je de units van de zijkant van het board overzetten/ verplaatsen naar het board in de eerste 2 rijen (0 en 1) of rij 6 en 7.
		public override void HandleInput(InputHelper inputHelper)
		{
			base.HandleInput(inputHelper);

			// select unit + tower + see where you can place these on the gridboard?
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
				// wanneer linkermuisknop drukt op geldige gridboard plaats de unit op de grid/ muispositie.
				Vector2Int gridPos = _gameBoard.ScreenPositionToGridPosition(inputHelper.MousePosition);

				if (gridPos.X >= 0 && gridPos.Y >= 0 &&
					gridPos.X < _gameBoard.BoardSize.X &&
					gridPos.Y < _gameBoard.BoardSize.Y &&
					PlacementCheck(gridPos) && !CheckIfNotAtSameTile(gridPos))
				{
					Vector2Int screenPos = _gameBoard.GridPositionToScreenPosition(gridPos);
					Vector2 placePosition = new Vector2(
					screenPos.X + _gameBoard.TileSize / 2f
					, screenPos.Y + _gameBoard.TileSize / 2f);

					_selectedObject.Position = placePosition;
					_placedObjects.Add(gridPos, _selectedObject);
					_moveObjectsToPlace.Remove(_selectedObject);
					_selectedObject = null;

					// check if not 2 pieces are on same tile.
					CheckIfGoToNextState();

				}
			}
		}
		// TODO: zorg dat je kan zien welke gridvelden je kan gebruiken om een unit te plaatsen
		// , dus je kan als je team blauw bent je stukken in rijen 0 en 1 plaatsen en als rood zijnde kan je je stukken in 6 en 7 plaatsen.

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
						Vector2Int gridpos = new Vector2Int(x, y);

						if (PlacementCheck(gridpos))
						{
							Color highlightColor;
							if (_teamColor == TeamColor.Blue)
							{
								highlightColor = Color.Blue;
							}
							else
							{
								highlightColor = Color.Red;
							}
							// 	Vector2Int screenPos = GridPositionToScreenPosition(gridPosition);

							// 	spriteBatch.Draw(GameEnvironment.AssetManager.GetSprite("Images/Tiles/TileOverlayMovement"),
							// 	_gameBoard.GetCellBounds(gridpos),
							// 	highlightColor * 0.3f);
							// }
						}
					}
				}
			}
		}
	}
}
