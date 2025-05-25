using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Blok3Game.Units;
using System;
using System.Collections.Generic;
using Blok3Game.GameStates;
using Blok3Game.Engine.GameObjects;

namespace Blok3Game.Engine.UI;

public class TurnOrderBar : GameObject
{
	private List<TurnOrderEntry> entries;
	private int selectedIndex;
	private const int EntrySpacing = 2;
	private const int BarHeight = 64;

	private readonly static Color BlueColor = new Color(0, 32, 192, 255);
	private readonly static Color RedColor = new Color(160, 0, 0, 255);

	public TurnOrderBar(Vector2 position)
	{
		entries = new List<TurnOrderEntry>();
		selectedIndex = 0;
		Position = position;
	}

	public void AddEntries(Unit[] units)
	{

		for (int i = 0; i < units.Length; i++)
		{
			AddEntry(units[i]);
		}
	}

	public void ClearEntries()
	{
		entries.Clear();
		selectedIndex = 0;
	}

	public void AddEntry(Unit unit)
	{
		TeamColor teamColor = unit.TeamColor;
		Color entryColor = teamColor == TeamColor.Blue ? BlueColor : RedColor;
		entries.Add(new TurnOrderEntry(unit, entryColor));
	}

	public void SelectEntry(int index)
	{
		if (index >= 0 && index < entries.Count)
		{
			selectedIndex = index;
		}
	}


	public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
	{
		base.Draw(gameTime, spriteBatch);
		Vector2 entryPosition = Position;
		for (int i = 0; i < entries.Count; i++)
		{
			bool isSelected = i == selectedIndex;
			entries[i].Draw(spriteBatch, entryPosition, isSelected);
			entryPosition.X += TurnOrderEntry.EntryWidth + EntrySpacing;

			int isSelectedInt = isSelected ? 1 : 0;
			entryPosition.X += TurnOrderEntry.EntryWidth * (TurnOrderEntry.selectedScale - 1) * isSelectedInt;
			// these two lines are equivalent to the commented out code below but without branching so the cpu pipeline can optimize it better
			// if (isSelected)
			// {
			// 	entryPosition.X += TurnOrderEntry.EntryWidth * (TurnOrderEntry.selectedScale - 1);
			// }
		}
	}
}