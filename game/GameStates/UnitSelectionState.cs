using System.Collections.Generic;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.UI;
using Microsoft.Xna.Framework;
using Blok3Game.Units;
using Blok3Game.Engine.JSON;
using Blok3Game.Engine.SocketIOClient;
using Microsoft.Xna.Framework.Graphics;
using System.Runtime.CompilerServices;
using System.Timers;
using System.Diagnostics;
using System;



//TODO add server logic to handle unit selection for placement
namespace Blok3Game.GameStates
{
	public class UnitSelectionState : GameObjectList
	{
		// frames for selected units
		public SpriteGameObject teamFrame;
		private UnitManager unitManager;

		Stopwatch selectTimeElapsed = new Stopwatch();


		private SpriteGameObject _selectionTitle;
		private bool KamikazeSelected = false;
		private bool BansheeSelected = false;
		private bool KnightSelected = false;
		private bool WizardSelected = false;
		private bool YetiSelected = false;
		private SpriteGameObject knightFrame;
		private SpriteGameObject yetiFrame;
		private SpriteGameObject kamikazeFrame;
		private SpriteGameObject bansheeFrame;
		private SpriteGameObject wizardFrame;



		List<SpriteGameObject> teamFrames = new List<SpriteGameObject>();
		private List<UnitType> SelectedList = new List<UnitType>();
		public List<UnitType> SelectedUnits => SelectedList;
		List<bool> frameUsed = new List<bool> { false, false, false };

		public UnitSelectionState() : base()
		{

			SocketClient.Instance.SubscribeToDataPacket<UnitsSelectedPacket>(handleUnitsSelectedMessages);

			_selectionTitle = new SpriteGameObject("Images/UI/Selection_Title", 0, "UnitSelectionTitle");
			_selectionTitle.Scale = 0.3f;
			_selectionTitle.Origin = new Vector2(_selectionTitle.Width / 2, _selectionTitle.Height / 2);
			_selectionTitle.Position = new Vector2(GameEnvironment.Screen.X / 4, 30);
			Add(_selectionTitle);

			// team frames
			for (int i = 0; i < 3; i++)
			{
				var teamFrame = new SpriteGameObject("Images/UI/UnitButtons/UnitFrame", 0, "TeamFrame" + i);
				teamFrame.Origin = new Vector2(teamFrame.Width / 2, teamFrame.Height / 2);
				teamFrame.Scale = 1.3f;
				teamFrame.Position = new Vector2(GameEnvironment.Screen.X / 8 * (i + 3), 250);
				teamFrames.Add(teamFrame);
				Add(teamFrame);
			}


			// unit buttons
			unitManager = new UnitManager();

			// adding sprite frames for the units
			UnitType knightGuy = unitManager.KnightGuy;
			knightFrame = new SpriteGameObject("Images/Units/BlueKnight", 0, "KnightFrame");
			knightFrame.Origin = new Vector2(knightFrame.Width / 2, knightFrame.Height / 2);
			knightFrame.Scale = 2f;

			UnitType Yeti = unitManager.Yeti;
			yetiFrame = new SpriteGameObject("Images/Units/Yeti", 0, "yetiFrame");
			yetiFrame.Origin = new Vector2(yetiFrame.Width / 2, yetiFrame.Height / 2);
			yetiFrame.Scale = 2f;

			UnitType kamikaze = unitManager.Kamikaze;
			kamikazeFrame = new SpriteGameObject("Images/Units/BlueKamikaze", 0, "kamikazeFrame");
			kamikazeFrame.Origin = new Vector2(kamikazeFrame.Width / 2, kamikazeFrame.Height / 2);
			kamikazeFrame.Scale = 2f;

			UnitType banshee = unitManager.Banshee;
			bansheeFrame = new SpriteGameObject("Images/Units/Banshee", 0, "bansheeFrame");
			bansheeFrame.Origin = new Vector2(bansheeFrame.Width / 2, bansheeFrame.Height / 2);
			bansheeFrame.Scale = 2f;

			UnitType wizard = unitManager.Wizard;
			wizardFrame = new SpriteGameObject("Images/Units/BlueWizard", 0, "wizardFrame");
			wizardFrame.Origin = new Vector2(wizardFrame.Width / 2, wizardFrame.Height / 2);
			wizardFrame.Scale = 2f;


			// continue button 

			Button continueButton = new Button(new Vector2(GameEnvironment.Screen.X - 250, GameEnvironment.Screen.Y / 2), 1f, "MenuButton");
			continueButton.Text = "Continue";
			continueButton.Clicked += (sender) =>
			{
				if (SelectedList.Count > 2)
				{
					GameEnvironment.GameStateManager.SwitchTo(GameStateManager.UNIT_PLACE_STATE);
				}
			};
			Add(continueButton);


			// defence units

			Button KnightButton = new Button(new Vector2(GameEnvironment.Screen.X / 12 * 1, GameEnvironment.Screen.Y / 3 * 2), 1f, "UnitButtons/Knight_Button@1x4");
			KnightButton.Text = " ";
			KnightButton.Clicked += (sender) =>
			{
				if (SelectedList.Count < 3 && !KnightSelected)
				{
					KnightSelected = true;
					selectUnit(knightGuy, knightFrame);
				}
				else if (KnightSelected)
				{
					KnightSelected = false;
					removeUnit(knightGuy, knightFrame, -1);

				}
			};

			Button YetiButton = new Button(new Vector2(GameEnvironment.Screen.X / 12 * 2, GameEnvironment.Screen.Y / 3 * 2), 1f, "UnitButtons/Yeti_Button@1x4");
			YetiButton.Text = " ";
			YetiButton.Clicked += (sender) =>
			{
				if (SelectedList.Count < 3 && !YetiSelected)
				{
					YetiSelected = true;
					selectUnit(Yeti, yetiFrame);
				}
				else if (YetiSelected)
				{
					YetiSelected = false;
					removeUnit(Yeti, yetiFrame, -1);
				}
			};

			// attack units

			Button KamikazeButton = new Button(new Vector2(GameEnvironment.Screen.X / 12 * 5, GameEnvironment.Screen.Y / 3 * 2), 1f, "UnitButtons/Kamikaze_Button@1x4");
			KamikazeButton.Text = " ";
			KamikazeButton.Clicked += (sender) =>
			{
				if (SelectedList.Count < 3 && !KamikazeSelected)
				{
					KamikazeSelected = true;
					selectUnit(kamikaze, kamikazeFrame);
				}
				else if (KamikazeSelected)
				{
					KamikazeSelected = false;
					removeUnit(kamikaze, kamikazeFrame, -1);

				}
			};


			Button BansheeButton = new Button(new Vector2(GameEnvironment.Screen.X / 12 * 6, GameEnvironment.Screen.Y / 3 * 2), 1f, "UnitButtons/Banshee_Button@1x4");
			BansheeButton.Text = " ";
			BansheeButton.Clicked += (sender) =>
			{
				if (SelectedList.Count < 3 && !BansheeSelected)
				{
					BansheeSelected = true;
					selectUnit(banshee, bansheeFrame);
				}
				else if (BansheeSelected)
				{
					BansheeSelected = false;
					removeUnit(banshee, bansheeFrame, -1);

				}
			};

			// suport units

			Button WizardButton = new Button(new Vector2(GameEnvironment.Screen.X / 12 * 9, GameEnvironment.Screen.Y / 3 * 2), 1f, "UnitButtons/Wizard_Button@1x4");
			WizardButton.Text = " ";
			WizardButton.Clicked += (sender) =>
			{

				if (SelectedList.Count < 3 && !WizardSelected)
				{
					WizardSelected = true;
					selectUnit(wizard, wizardFrame);
				}
				else if (WizardSelected)
				{
					WizardSelected = false;
					removeUnit(wizard, wizardFrame, -1);
				}

			};
			Add(KnightButton);
			Add(YetiButton);

			Add(KamikazeButton);
			Add(BansheeButton);

			Add(WizardButton);



		}

		public void handleUnitsSelectedMessages(UnitsSelectedPacket selectedPacket)
		{

			// locaal switch but keeping the data packet for future use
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

			SelectedList.Add(unit);
			unitFrame.Position = teamFrames[openIndex].Position;
			Add(unitFrame);

			frameUsed[openIndex] = true;
		}

		private void removeUnit(UnitType unit, SpriteGameObject unitFrame, int unitFrameIndex)
		{
			SelectedList.Remove(unit);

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



