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
		private SpriteGameObject KamikazeFrame;
		private SpriteGameObject KnightFrame;
		private List<UnitType> SelectedList = new List<UnitType>();

		public UnitSelectionState() : base()
		{

			// team frames
			Frame1 = new SpriteGameObject("Images/UI/UnitButtons/UnitFrame", 0, "Frame1");
			Frame1.Scale = 1.5f;
			Frame1.Origin = new Vector2(Frame1.Width / 2, Frame1.Height / 2);
			Frame1.Position = new Vector2(GameEnvironment.Screen.X / 2 - Frame1.Width, GameEnvironment.Screen.Y / 3 * 1);
			Add(Frame1);

			Frame2 = new SpriteGameObject("Images/UI/UnitButtons/UnitFrame", 0, "Frame2");
			Frame2.Scale = 1.5f;

			Frame2.Origin = new Vector2(Frame2.Width / 2, Frame2.Height / 2);
			Frame2.Position = new Vector2(GameEnvironment.Screen.X / 2, GameEnvironment.Screen.Y / 3 * 1);
			Add(Frame2);

			Frame3 = new SpriteGameObject("Images/UI/UnitButtons/UnitFrame", 0, "Frame3");
			Frame3.Scale = 1.5f;

			Frame3.Origin = new Vector2(Frame3.Width / 2, Frame3.Height / 2);
			Frame3.Position = new Vector2(GameEnvironment.Screen.X / 2 + Frame3.Width, GameEnvironment.Screen.Y / 3 * 1);
			Add(Frame3);

			//	_texture = GameEnvironment.AssetManager.GetSprite("Images/UI/UnitButtons/UnitFrame");

			// unit buttons
			Button KamikazeButton = new Button(new Vector2(GameEnvironment.Screen.X / 6 * 3, GameEnvironment.Screen.Y / 3 * 2), 1f, "UnitButtons/Kamikaze_Button@1x4");
			KamikazeButton.Text = " ";
			KamikazeButton.Clicked += (sender) =>
			{
				if (SelectedList.Count < 3)
				{
					{
						UnitManager unitManager = new UnitManager();
						UnitType kamikaze = unitManager.Kamikaze;
						SelectedList.Add(kamikaze);
						KamikazeFrame = new SpriteGameObject("Images/Units/BlueKamikaze", 0, "KamikazeFrame");
						Add(KamikazeFrame);
						KamikazeFrame.Position = Frame1.Position;
						Frame1.Visible = true;
					}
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
