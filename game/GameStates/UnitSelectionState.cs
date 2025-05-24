using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.UI;
using Microsoft.Xna.Framework; 

namespace Blok3Game.GameStates
{
	public class UnitSelectionState : GameObjectList
	{
		public UnitSelectionState() : base()
		{
			Button KamikazeButton = new Button(new Vector2(GameEnvironment.Screen.X / 6 * 3, GameEnvironment.Screen.Y / 3 * 2), 1f, "UnitButtons/Kamikaze_Button@1x4");
			KamikazeButton.Text = " ";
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
