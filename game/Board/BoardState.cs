using System.Collections.Generic;
using Blok3Game.Engine;
using Blok3Game.Units;

namespace Blok3Game.Board;

public class BoardState
{
	public Unit[] Units { get; set; }

	public Tower BeginningPlayerTower { get; }
	public Tower SecondPlayerTower { get; }

	//TODO: when Tile Effects are implemented change <int> to <TileEffect>
	public List<int> TileEffects { get; }

	public BoardState()
	{
		Units = new Unit[2];
		BeginningPlayerTower = null;
		SecondPlayerTower = null;
		TileEffects = new List<int>();
	}

	public BoardState(Unit[] units, Tower beginningPlayerTower, Tower secondPlayerTower)
	{
		Units = units;
		BeginningPlayerTower = beginningPlayerTower;
		SecondPlayerTower = secondPlayerTower;
		TileEffects = new List<int>();
	}

	public Unit GetUnitFromPosition(Vector2Int position)
	{
		foreach (var unit in Units)
		{
			if (unit.Position.Equals(position))
			{
				return unit; // Return the first unit found at the specified position
			}
		}

		return null; // No unit found at the specified position
	}

	public Tower GetTowerFromPosition(Vector2Int position)
	{
		if (BeginningPlayerTower != null && BeginningPlayerTower.Position.Equals(position))
		{
			return BeginningPlayerTower;
		}

		if (SecondPlayerTower != null && SecondPlayerTower.Position.Equals(position))
		{
			return SecondPlayerTower;
		}

		return null; // No tower found at the specified position
	}
}
