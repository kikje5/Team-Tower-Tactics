using System;
using System.Collections.Generic;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Board;
using Blok3Game.Engine;
using Blok3Game.Units;
using Microsoft.Xna.Framework.Graphics;
using Blok3Game.Engine.Helpers;
using System.Numerics;
using Blok3Game.Engine.UI;

namespace Blok3Game.GameStates
{
	public class UnitPlacementState : GameObjectList
	{
		// variabelen
		private TeamColor _teamColor;
		private GameBoard _gameBoard;
		private List<Unit> _unitsToPlace;
		private List<Tower> _towerToPlace;
		private List<Unit> _placedUnits;
		private Unit _draggedUnit;
		public bool placementWorks = false;
		private Button _continueButton;

		public UnitPlacementState(GameBoard gameBoard, TeamColor teamColor, List<Unit> UnitsToPlace) : base()
		{
			//TODO: Make Unit Placement Screen
			_gameBoard = gameBoard;
			_teamColor = teamColor;
			_unitsToPlace = new List<Unit>(UnitsToPlace);
			_placedUnits = new List<Unit>();
			_draggedUnit = null;

			// tijdelijke plaats waar je de units ziet, die je gekozen heb naast het board
			int startX = GameEnvironment.Screen.X - 150;
			int startY = 100;
			int spaceBetweenUnits = 100;

			foreach (var unit in _unitsToPlace)
			{
				// geeft het een positie en voeg er bij elke unit 100 afstand aantoe.
				unit.Position = new Vector2Int(startX, startY);
				startY += spaceBetweenUnits;
				Add(unit);
				// voeg toren toe
			}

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


				// toon button te voorschijn wanneer alle units en torens zijn geplaatst om de game te starten.
				if (_unitsToPlace.Count == 0)
				{
					_continueButton.Disabled = false;
				}
				else
				{
					_continueButton.Disabled = true;
				}
			}
		}

		// TODO: zorg dat je kan zien welke gridvelden je kan gebruiken om een unit te plaatsen.

	}
}
