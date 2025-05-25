using Blok3Game.Units;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Blok3Game.Engine.UI;

public class TurnOrderEntry
{
	public Unit Unit;
	public Texture2D EntryTexture;
	public static int EntryWidth = 52; // Width of the entry texture
	public static int EntryHeight = 64; // Height of the entry texture
	public static float selectedScale = 1.2f; // Scale factor for selected entry

	public TurnOrderEntry(Unit unit, Color color)
	{
		Unit = unit;
		EntryTexture = InitiativeEntryTextureGenerator.GenerateEntryTexture(unit, color);
	}


	public void Draw(SpriteBatch spriteBatch, Vector2 position, bool isSelected = false)
	{
		if (!isSelected)
		{
			Rectangle notSelectedRect = new Rectangle((int)position.X, (int)position.Y, EntryWidth, EntryHeight);
			spriteBatch.Draw(EntryTexture, notSelectedRect, Color.White * 0.5f);
		}
		else
		{
			Rectangle selectedRect = new Rectangle((int)position.X, (int)position.Y, (int)(EntryWidth * selectedScale), (int)(EntryTexture.Height * selectedScale));
			spriteBatch.Draw(EntryTexture, selectedRect, Color.White);
		}

	}

}
