using System.Collections.Generic;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.UI;
using Microsoft.Xna.Framework;
using Blok3Game.Units;
using Microsoft.Xna.Framework.Graphics;
using System.Runtime.CompilerServices;

//TODO add server logic to handle unit selection for placement
namespace Blok3Game.GameStates
{
	public class UnitSelectionState : GameObjectList
	{
		// frames for selected units
		public SpriteGameObject teamFrame;

		private SpriteGameObject _selectionTitle;
		private bool KamikazeSelected = false;
		private bool BansheeSelected = false;
		private bool KnightSelected = false;
		private bool WizardSelected = false;
		private bool YetiSelected = false;
		private SpriteGameObject knightFrame;



		List<SpriteGameObject> teamFrames = new List<SpriteGameObject>();
		private List<UnitType> SelectedList = new List<UnitType>();
		List<bool> frameUsed = new List<bool> { false, false, false };

		public UnitSelectionState() : base()
		{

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
			UnitManager unitManager = new UnitManager();

			// defence units
			Button KnightButton = new Button(new Vector2(GameEnvironment.Screen.X / 12 * 1, GameEnvironment.Screen.Y / 3 * 2), 1f, "UnitButtons/Knight_Button@1x4");
			KnightButton.Text = " ";
			KnightButton.Clicked += (sender) =>
			{
				UnitType knightGuy = unitManager.KnightGuy;

				if (SelectedList.Count < 3 && !KnightSelected)
				{
					KnightSelected = true;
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

					SelectedList.Add(knightGuy);

					// Use the class-level knightFrame, not a new one
					knightFrame = new SpriteGameObject("Images/Units/BlueKnight", 0, "KnightFrame");
					knightFrame.Origin = new Vector2(knightFrame.Width / 2, knightFrame.Height / 2);
					knightFrame.Scale = 2f;
					knightFrame.Position = teamFrames[openIndex].Position;
					Add(knightFrame);

					frameUsed[openIndex] = true;
				}
				else if (KnightSelected)
				{
					SelectedList.Remove(knightGuy);
					KnightSelected = false;

					if (knightFrame != null)
					{
						int knightFrameIndex = -1;
						for (int i = 0; i < teamFrames.Count; i++)
						{
							if (knightFrame.Position == teamFrames[i].Position)
							{
								knightFrameIndex = i;
								break;
							}
						}
						if (knightFrameIndex != -1)
						{
							frameUsed[knightFrameIndex] = false; // Reset frame
						}
						Remove(knightFrame);
					}
				}
			};

			Button YetiButton = new Button(new Vector2(GameEnvironment.Screen.X / 12 * 2, GameEnvironment.Screen.Y / 3 * 2), 1f, "UnitButtons/Yeti_Button@1x4");
			YetiButton.Text = " ";
			YetiButton.Clicked += (sender) =>
			{
				{
					if (SelectedList.Count < 3 && !YetiSelected)
					{
						YetiSelected = true;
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

						UnitType Yeti = unitManager.Yeti;
						SelectedList.Add(Yeti);

						var YetiFrame = new SpriteGameObject("Images/Units/Yeti", 0, "YetiFrame");
						YetiFrame.Origin = new Vector2(YetiFrame.Width / 2, YetiFrame.Height / 2);
						YetiFrame.Scale = 2f;
						YetiFrame.Position = teamFrames[openIndex].Position;
						Add(YetiFrame);

						frameUsed[openIndex] = true;
					}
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

					UnitType kamikaze = unitManager.Kamikaze;
					SelectedList.Add(kamikaze);

					var KamikazeFrame = new SpriteGameObject("Images/Units/BlueKamikaze", 0, "KamikazeFrame");
					KamikazeFrame.Origin = new Vector2(KamikazeFrame.Width / 2, KamikazeFrame.Height / 2);
					KamikazeFrame.Scale = 2f;
					KamikazeFrame.Position = teamFrames[openIndex].Position;
					Add(KamikazeFrame);

					frameUsed[openIndex] = true;
				}
			};



			Button BansheeButton = new Button(new Vector2(GameEnvironment.Screen.X / 12 * 6, GameEnvironment.Screen.Y / 3 * 2), 1f, "UnitButtons/Banshee_Button@1x4");
			BansheeButton.Text = " ";
			BansheeButton.Clicked += (sender) =>
			{
				if (SelectedList.Count < 3 && !BansheeSelected)
				{
					BansheeSelected = true;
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

					UnitType Banshee = unitManager.Banshee;
					SelectedList.Add(Banshee);

					var BansheeFrame = new SpriteGameObject("Images/Units/Banshee", 0, "BansheeFrame");
					BansheeFrame.Origin = new Vector2(BansheeFrame.Width / 2, BansheeFrame.Height / 2);
					BansheeFrame.Scale = 2f;
					BansheeFrame.Position = teamFrames[openIndex].Position;
					Add(BansheeFrame);

					frameUsed[openIndex] = true;
				}
			};
			// suport units



			Button WizardButton = new Button(new Vector2(GameEnvironment.Screen.X / 12 * 9, GameEnvironment.Screen.Y / 3 * 2), 1f, "UnitButtons/Wizard_Button@1x4");
			WizardButton.Text = " ";
			WizardButton.Clicked += (sender) =>
			{
				{
					if (SelectedList.Count < 3 && !WizardSelected)
					{
						WizardSelected = true;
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

						UnitType Wizard = unitManager.Wizard;
						SelectedList.Add(Wizard);

						var WizardFrame = new SpriteGameObject("Images/Units/BlueWizard", 0, "WizardFrame");
						WizardFrame.Origin = new Vector2(WizardFrame.Width / 2, WizardFrame.Height / 2);
						WizardFrame.Scale = 2f;
						WizardFrame.Position = teamFrames[openIndex].Position;
						Add(WizardFrame);

						frameUsed[openIndex] = true;
					}
				}
			};
			Add(KnightButton);
			Add(YetiButton);

			Add(KamikazeButton);
			Add(BansheeButton);

			Add(WizardButton);


			//TODO: add if statement for continue if 3 units selected
			if (SelectedList.Count > 2)
			{
				Button continueButton = new Button(new Vector2(GameEnvironment.Screen.X - 500, GameEnvironment.Screen.Y / 2), 1f, "MenuButton");
				continueButton.Text = "Continue";
				continueButton.Clicked += (sender) =>
				{
					//GameStateManager.SwitchTo(GameStateManager.UNIT_PLACE_STATE);
				};
				Add(continueButton);
			}

		}
		public override void Update(GameTime gameTime)
		{
			base.Update(gameTime);

		}
	}

}


