using System.Collections.Generic;
using Blok3Game.Engine;
using Blok3Game.Units;

namespace Blok3Game.Board;

public class BoardState
{
	public Unit[] MyUnits { get; }
	public Unit[] OpponentUnits { get; }

	//TODO: change type of towers to tower
	public Unit MyTower { get; }
	public Unit OpponentTower { get; }

	//TODO: when Tile Effects are implemented change <int> to <TileEffect>
	public List<int> TileEffects { get; }

	public BoardState(int unitAmount)
	{
		Unit[] myUnits = new Unit[unitAmount];
		Unit[] opponentUnits = new Unit[unitAmount];
		TileEffects = new List<int>();
	}
}