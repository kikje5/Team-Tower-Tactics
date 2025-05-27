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

namespace Blok3Game.GameStates
{
	public class UnitPlacementState : GameObjectList
	{
		// variabelen
		private TeamColor _teamColor;
		private GameBoard _gameBoard;
		private List<SpriteGameObject> _moveObjectsToPlace;
		private SpriteGameObject _draggedObject;
		private Tower _myTower;
		private Tower _opponentTower;
		public bool placementWorks = false;
		private Button _continueButton;

		public UnitPlacementState(GameBoard gameBoard, TeamColor teamColor, List<SpriteGameObject> moveObjectsToPlace) : base()
		{
			//TODO: Make Unit Placement Screen
			_gameBoard = gameBoard;
			_teamColor = teamColor;
			_moveObjectsToPlace = moveObjectsToPlace;

			_draggedObject = null;

			// tijdelijke plaats waar je de units ziet, die je gekozen heb naast het board
			int startX = GameEnvironment.Screen.X - 150;
			int startY = 100;
			int spaceBetweenUnits = 100;

			foreach (var unit in _moveObjectsToPlace)
			{
				// geeft het een positie en voeg er bij elke unit 100 afstand aantoe.
				unit.Position = new Vector2(startX, startY);
				startY += spaceBetweenUnits;
			}

			_myTower = new Tower(new Vector2Int (startX, startY), 3, 10, "Images/Towers/BlueTower"); // dit moet blueTower image zijn.
			// _opponentTower = new Tower(new Vector2Int (startX, startY), 3, 10, "Frame");
			_moveObjectsToPlace.Add(_myTower);
			// _moveObjectsToPlace.Add(_opponentTower);

			// add button to confirm if all units + towers are placed, when true, button pressed will start game.
			_continueButton = new Button(new Vector2(GameEnvironment.Screen.X - 500, GameEnvironment.Screen.Y / 2), 1f, "MenuButton");
			_continueButton.Text = "Continue";
			_continueButton.Clicked += (sender) =>
			{
				GameEnvironment.GameStateManager.SwitchTo(GameStateManager.GAME_STATE);
			};
			_continueButton.Disabled = true;
			Add(_continueButton);

		}

		// hier ga je de units van de zijkant van het board overzetten/ verplaatsen naar het board in de eerste 2 rijen (0 en 1) of rij 6 en 7.

		public override void HandleInput(InputHelper inputHelper)
		{
			base.HandleInput(inputHelper);

			if (inputHelper.MouseLeftButtonPressed)
			{
				// selecteer de unit.
			}

			if (inputHelper.MouseLeftButtonReleased)
			{
				// wanneer linkermuisknop drukt op geldige gridboard plaats de unit op de grid/ muispositie.


				// toon button te voorschijn wanneer alle units en torens zijn geplaatst om de game te starten
				_continueButton.Disabled = _moveObjectsToPlace.Count <= 0;
			}
		}

		// TODO: zorg dat je kan zien welke gridvelden je kan gebruiken om een unit te plaatsen
		// , dus je kan als je team blauw bent je stukken in rijen 0 en 1 plaatsen en als rood zijnde kan je je stukken in 6 en 7 plaatsen.
		public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
		{
			base.Draw(gameTime, spriteBatch);

			if (_draggedObject != null)
			{
				for (int x = 0; x < _gameBoard.BoardSize.X; x++)
				{

				}
			}
        }
	}
}
