using System.Collections.Generic;
using Blok3Game.Engine;
using Blok3Game.Units;

namespace Blok3Game.Board;

public class BoardState
{
	public Unit[] AllUnits { get; }
	public Unit[] MyUnits { get; }
	public Unit[] OpponentUnits { get; }

	//TODO: change type of towers to tower
	public Tower MyTower { get; }
	public Tower OpponentTower { get; }

	//TODO: when Tile Effects are implemented change <int> to <TileEffect>
	public List<int> TileEffects { get; }

	public BoardState(Unit[] allUnits, Unit[] myUnits, Unit[] opponentUnits, Tower myTower, Tower opponentTower)
	{
		allUnits = allUnits;
		MyUnits = myUnits;
		OpponentUnits = opponentUnits;
		MyTower = myTower;
		OpponentTower = opponentTower;
		TileEffects = new List<int>();
	}
}
