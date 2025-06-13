using System.Collections.Generic;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.UI;
using Microsoft.Xna.Framework;
using Blok3Game.Units;
using Blok3Game.Engine.JSON;
using Blok3Game.Engine.SocketIOClient;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

using System.Runtime.CompilerServices;
using System.Timers;
using System.Diagnostics;
using System;
using Blok3Game.Board;



//TODO add server logic to handle unit selection for placement
namespace Blok3Game.GameStates
{
	public class UnitSelectionState : GameObjectList
	{
		// frames for selected units
		public SpriteGameObject teamFrame;
		private UnitManager _unitManager;
		public bool IsBeginningPlayer;

		Stopwatch selectTimeElapsed = new Stopwatch();


		private SpriteGameObject _selectionTitle;
		private SpriteGameObject _selectionBackground;
		private bool _kamikazeSelected = false;
		private bool _bansheeSelected = false;
		private bool _knightSelected = false;
		private bool _wizardSelected = false;
		private bool _yetiSelected = false;
		private SpriteGameObject _knightFrame;
		private TextGameObject _knightInfo;
		private SpriteGameObject _yetiFrame;
		private TextGameObject _yetiInfo;
		private SpriteGameObject _kamikazeFrame;
		private TextGameObject _kamikazeInfo;
		private SpriteGameObject _bansheeFrame;
		private TextGameObject _bansheeInfo;
		private SpriteGameObject _wizardFrame;
		private TextGameObject _wizardInfo;
		private int _framePositionY = 300;



		List<SpriteGameObject> teamFrames = new List<SpriteGameObject>();
		private List<UnitType> _selectedList = new List<UnitType>();
		public List<UnitType> SelectedUnits => _selectedList;
		List<bool> frameUsed = new List<bool> { false, false, false };

		private GameBoard _gameBoard;
		private TeamColor _teamColor;
		private BoardState _boardState;

		public UnitSelectionState(GameBoard gameBoard, TeamColor teamColor, BoardState boardState) : base()
		{

			_gameBoard = gameBoard;
			_teamColor = teamColor;
			_boardState = boardState;

			SocketClient.Instance.SubscribeToDataPacket<UnitsSelectedPacket>(HandleUnitsSelectedMessages);

			_selectionBackground = new SpriteGameObject("Images/UI/Selection_Background", 0, "UnitSelectionBackground");
			_selectionBackground.Scale = 1f;
			Add(_selectionBackground);

			_selectionTitle = new SpriteGameObject("Images/UI/Selection_Title", 0, "UnitSelectionTitle");
			_selectionTitle.Scale = 0.3f;
			_selectionTitle.Origin = new Vector2(_selectionTitle.Width / 2, _selectionTitle.Height / 2);
			_selectionTitle.Position = new Vector2(GameEnvironment.Screen.X / 4, 17);
			Add(_selectionTitle);

			// team frames
			for (int i = 0; i < 3; i++)
			{
				var teamFrame = new SpriteGameObject("Images/UI/UnitButtons/UnitFrame", 0, "TeamFrame" + i);
				teamFrame.Origin = new Vector2(teamFrame.Width / 2, teamFrame.Height / 2);
				teamFrame.Scale = 1.3f;
				teamFrame.Position = new Vector2(GameEnvironment.Screen.X / 8 * (i + 3), 200);
				teamFrames.Add(teamFrame);
				Add(teamFrame);
			}


			// unit buttons
			_unitManager = new UnitManager();

			// adding sprite frames for the units
			UnitType knightGuy = _unitManager.KnightGuy;
			_knightFrame = new SpriteGameObject("Images/Units/BlueKnight", 0, "_KnightFrame");
			_knightFrame.Origin = new Vector2(_knightFrame.Width / 2, _knightFrame.Height / 2);
			_knightFrame.Scale = 2f;
			_knightInfo = new TextGameObject("Fonts/SpriteFont", 1, "text");
			_knightInfo.Position = new Vector2(GameEnvironment.Screen.X / 9 * 1, 400);
			_knightInfo.Text = "Knight" + "\n" +
						"Damage: " + knightGuy.Damage + "\n" +
						"Health: " + knightGuy.MaxHealth + "\n" +
						"Initiative: " + knightGuy.Initiative + "\n" +
						"Movement: " + knightGuy.Movement + "\n" +
						"Attack Range: " + knightGuy.AttackRange;
			Add(_knightInfo);


			UnitType Yeti = _unitManager.Yeti;
			_yetiFrame = new SpriteGameObject("Images/Units/Yeti", 0, "_yetiFrame");
			_yetiFrame.Origin = new Vector2(_yetiFrame.Width / 2, _yetiFrame.Height / 2);
			_yetiFrame.Scale = 2f;
			_yetiInfo = new TextGameObject("Fonts/SpriteFont", 1, "text");
			_yetiInfo.Position = new Vector2(GameEnvironment.Screen.X / 9 * 2, 400);
			UnitTextInfo(Yeti, _yetiInfo);

			UnitType kamikaze = _unitManager.Kamikaze;
			_kamikazeFrame = new SpriteGameObject("Images/Units/BlueKamikaze", 0, "_kamikazeFrame");
			_kamikazeFrame.Origin = new Vector2(_kamikazeFrame.Width / 2, _kamikazeFrame.Height / 2);
			_kamikazeFrame.Scale = 2f;
			_kamikazeInfo = new TextGameObject("Fonts/SpriteFont", 1, "text");
			_kamikazeInfo.Position = new Vector2(GameEnvironment.Screen.X / 9 * 5, 400);
			UnitTextInfo(kamikaze, _kamikazeInfo);

			UnitType banshee = _unitManager.Banshee;
			_bansheeFrame = new SpriteGameObject("Images/Units/Banshee", 0, "_bansheeFrame");
			_bansheeFrame.Origin = new Vector2(_bansheeFrame.Width / 2, _bansheeFrame.Height / 2);
			_bansheeFrame.Scale = 2f;
			_bansheeInfo = new TextGameObject("Fonts/SpriteFont", 1, "text");
			_bansheeInfo.Position = new Vector2(GameEnvironment.Screen.X / 9 * 6, 400);
			UnitTextInfo(banshee, _bansheeInfo);

			UnitType wizard = _unitManager.Wizard;
			_wizardFrame = new SpriteGameObject("Images/Units/BlueWizard", 0, "_wizardFrame");
			_wizardFrame.Origin = new Vector2(_wizardFrame.Width / 2, _wizardFrame.Height / 2);
			_wizardFrame.Scale = 2f;
			_wizardInfo = new TextGameObject("Fonts/SpriteFont", 1, "text");
			_wizardInfo.Position = new Vector2(GameEnvironment.Screen.X / 9 * 8, 400);
			UnitTextInfo(wizard, _wizardInfo);


			// continue button

			Button continueButton = new Button(new Vector2(GameEnvironment.Screen.X - 250, 200), 1f, "MenuButton");
			continueButton.Text = "Continue";
			continueButton.Clicked += (sender) =>
			{
				if (_selectedList.Count > 2)
				{
					var UnitPlacementState = new UnitPlacementState(_gameBoard, _teamColor, _selectedList, _boardState);
					GameEnvironment.GameStateManager.AddGameState(GameStateManager.UNIT_PLACE_STATE, UnitPlacementState);
					UnitPlacementState unitPlacementState = (UnitPlacementState)GameEnvironment.GameStateManager.GetGameState(GameStateManager.UNIT_PLACE_STATE);
					unitPlacementState._isBeginningPlayer = IsBeginningPlayer;
					unitPlacementState.SetTeamColor();
					GameEnvironment.GameStateManager.SwitchTo(GameStateManager.UNIT_PLACE_STATE);
				}
			};
			Add(continueButton);


			// defence units
			Button KnightButton = new Button(new Vector2(GameEnvironment.Screen.X / 9 * 1, _framePositionY), 1f, "UnitButtons/Knight_Button@1x4");
			KnightButton.Text = " ";
			KnightButton.Clicked += (sender) =>
			{
				if (_selectedList.Count < 3 && !_knightSelected)
				{
					_knightSelected = true;
					selectUnit(knightGuy, _knightFrame);
				}
				else if (_knightSelected)
				{
					_knightSelected = false;
					removeUnit(knightGuy, _knightFrame, -1);

				}
			};

			Button YetiButton = new Button(new Vector2(GameEnvironment.Screen.X / 9 * 2, _framePositionY), 1f, "UnitButtons/Yeti_Button@1x4");
			YetiButton.Text = " ";
			YetiButton.Clicked += (sender) =>
			{
				if (_selectedList.Count < 3 && !_yetiSelected)
				{
					_yetiSelected = true;
					selectUnit(Yeti, _yetiFrame);
				}
				else if (_yetiSelected)
				{
					_yetiSelected = false;
					removeUnit(Yeti, _yetiFrame, -1);
				}
			};

			// attack units
			Button KamikazeButton = new Button(new Vector2(GameEnvironment.Screen.X / 9 * 5, _framePositionY), 1f, "UnitButtons/Kamikaze_Button@1x4");
			KamikazeButton.Text = " ";
			KamikazeButton.Clicked += (sender) =>
			{
				if (_selectedList.Count < 3 && !_kamikazeSelected)
				{
					_kamikazeSelected = true;
					selectUnit(kamikaze, _kamikazeFrame);
				}
				else if (_kamikazeSelected)
				{
					_kamikazeSelected = false;
					removeUnit(kamikaze, _kamikazeFrame, -1);

				}
			};

			Button BansheeButton = new Button(new Vector2(GameEnvironment.Screen.X / 9 * 6, _framePositionY), 1f, "UnitButtons/Banshee_Button@1x4");
			BansheeButton.Text = " ";
			BansheeButton.Clicked += (sender) =>
			{
				if (_selectedList.Count < 3 && !_bansheeSelected)
				{
					_bansheeSelected = true;
					selectUnit(banshee, _bansheeFrame);
				}
				else if (_bansheeSelected)
				{
					_bansheeSelected = false;
					removeUnit(banshee, _bansheeFrame, -1);

				}
			};

			// suport units
			Button WizardButton = new Button(new Vector2(GameEnvironment.Screen.X / 9 * 8, _framePositionY), 1f, "UnitButtons/Wizard_Button@1x4");
			WizardButton.Text = " ";
			WizardButton.Clicked += (sender) =>
			{

				if (_selectedList.Count < 3 && !_wizardSelected)
				{
					_wizardSelected = true;
					selectUnit(wizard, _wizardFrame);
				}
				else if (_wizardSelected)
				{
					_wizardSelected = false;
					removeUnit(wizard, _wizardFrame, -1);
				}

			};
			Add(KnightButton);
			Add(YetiButton);

			Add(KamikazeButton);
			Add(BansheeButton);

			Add(WizardButton);





		}

		public void HandleUnitsSelectedMessages(UnitsSelectedPacket selectedPacket)
		{

			// locaal switch but keeping the data packet for future use
		}

		public virtual void UnitTextInfo(UnitType unit, TextGameObject text)
		{
			text.Text = unit.Name + "\n" +
						"Damage: " + unit.Damage + "\n" +
						"Health: " + unit.MaxHealth + "\n" +
						"Initiative: " + unit.Initiative + "\n" +
						"Movement: " + unit.Movement + "\n" +
						"Attack Range: " + unit.AttackRange;
			Add(text);
		}

		private void selectUnit(UnitType unit, SpriteGameObject unitFrame)
		{

			int openIndex = -1;

			for (int i = 0; i < frameUsed.Count; i++)
			{
				if (!frameUsed[i])
				{
					openIndex = i;
					break;
				}
			}

			if (openIndex == -1)
				return;

			_selectedList.Add(unit);
			unitFrame.Position = teamFrames[openIndex].Position;
			Add(unitFrame);

			frameUsed[openIndex] = true;
		}

		private void removeUnit(UnitType unit, SpriteGameObject unitFrame, int unitFrameIndex)
		{
			_selectedList.Remove(unit);

			if (unitFrame != null)
			{
				unitFrameIndex = -1;
				for (int i = 0; i < teamFrames.Count; i++)
				{
					if (unitFrame.Position == teamFrames[i].Position)
					{
						unitFrameIndex = i;
						break;
					}
				}
				if (unitFrameIndex != -1)
				{
					frameUsed[unitFrameIndex] = false; // Reset frame
				}
				Remove(unitFrame);
			}
		}
		public override void Update(GameTime gameTime)
		{

			base.Update(gameTime);

		}
	}
}
