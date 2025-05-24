using System.Collections.Generic;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.UI;
using Microsoft.Xna.Framework;
using Blok3Game.Units;
using Microsoft.Xna.Framework.Graphics;


namespace Blok3Game.GameStates
{
	public class UnitSelectionState : GameObjectList
	{
		// frames for selected units
		//TODO; make frames object in forloop
		private SpriteGameObject Frame1;
		private SpriteGameObject Frame2;
		private SpriteGameObject Frame3;

		public SpriteGameObject teamFrame;
		List<SpriteGameObject> teamFrames = new List<SpriteGameObject>();
		private SpriteGameObject KamikazeFrame;
		private SpriteGameObject KnightFrame;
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
				if (SelectedList.Count < 3)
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
						return; // All frames used, do nothing

					UnitManager unitManager = new UnitManager();
					UnitType kamikaze = unitManager.Kamikaze;
					SelectedList.Add(kamikaze);

					var KamikazeFrame = new SpriteGameObject("Images/Units/BlueKamikaze", 0, "KamikazeFrame");
					KamikazeFrame.Scale = 1.5f;
					KamikazeFrame.Position = teamFrames[openIndex].Position;
					Add(KamikazeFrame);

					frameUsed[openIndex] = true; // Mark the frame as used
				}
			};


			Button KnightButton = new Button(new Vector2(GameEnvironment.Screen.X / 6 * 2, GameEnvironment.Screen.Y / 3 * 2), 1f, "UnitButtons/Knight_Button@1x4");
			KnightButton.Text = " ";



			Button WizardButton = new Button(new Vector2(GameEnvironment.Screen.X / 6 * 4, GameEnvironment.Screen.Y / 3 * 2), 1f, "UnitButtons/Wizard_Button@1x4");
			WizardButton.Text = " ";

			Add(KamikazeButton);
			Add(KnightButton);
			Add(WizardButton);
		}
	}
}
