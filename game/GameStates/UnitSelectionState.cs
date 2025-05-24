using System.Collections.Generic;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.UI;
using Microsoft.Xna.Framework;
using Blok3Game.Units;
using Microsoft.Xna.Framework.Graphics;

//TODO add server logic to handle unit selection for placement
namespace Blok3Game.GameStates
{
	public class UnitSelectionState : GameObjectList
	{
		// frames for selected units
		public SpriteGameObject teamFrame;
		private bool KamikazeSelected = false;
		private bool KnightSelected = false;
		private bool WizardSelected = false;

		List<SpriteGameObject> teamFrames = new List<SpriteGameObject>();
		private List<UnitType> SelectedList = new List<UnitType>();
		List<bool> frameUsed = new List<bool> { false, false, false };

		public UnitSelectionState() : base()
		{

			// team frames
			for (int i = 0; i < 3; i++)
			{
				var teamFrame = new SpriteGameObject("Images/UI/UnitButtons/UnitFrame", 0, "TeamFrame" + i);
				teamFrame.Origin = new Vector2(teamFrame.Width / 2, teamFrame.Height / 2);
				teamFrame.Scale = 1.5f;
				teamFrame.Position = new Vector2(GameEnvironment.Screen.X / 6 * (i + 1), GameEnvironment.Screen.Y / 3 * 1);
				teamFrames.Add(teamFrame);
				Add(teamFrame);
			}


			// unit buttons
			Button KamikazeButton = new Button(new Vector2(GameEnvironment.Screen.X / 6 * 3, GameEnvironment.Screen.Y / 3 * 2), 1f, "UnitButtons/Kamikaze_Button@1x4");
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

					UnitManager unitManager = new UnitManager();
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


			Button KnightButton = new Button(new Vector2(GameEnvironment.Screen.X / 6 * 2, GameEnvironment.Screen.Y / 3 * 2), 1f, "UnitButtons/Knight_Button@1x4");
			KnightButton.Text = " ";
			KnightButton.Clicked += (sender) =>
			{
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

					UnitManager unitManager = new UnitManager();
					UnitType knightGuy = unitManager.KnightGuy;
					SelectedList.Add(knightGuy);

					var KnightFrame = new SpriteGameObject("Images/Units/BlueKnight", 0, "KnightFrame");
					KnightFrame.Origin = new Vector2(KnightFrame.Width / 2, KnightFrame.Height / 2);
					KnightFrame.Scale = 2f;
					KnightFrame.Position = teamFrames[openIndex].Position;
					Add(KnightFrame);

					frameUsed[openIndex] = true;
				}
			};



			Button WizardButton = new Button(new Vector2(GameEnvironment.Screen.X / 6 * 4, GameEnvironment.Screen.Y / 3 * 2), 1f, "UnitButtons/Wizard_Button@1x4");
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

						UnitManager unitManager = new UnitManager();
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
			}
				;

			Add(KamikazeButton);
			Add(KnightButton);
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
	}
}
