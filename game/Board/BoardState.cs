using System.Collections.Generic;
using Blok3Game.Engine;
using Blok3Game.Units;

namespace Blok3Game.Board;

public class BoardState
{
	public Unit[] BeginningPlayerUnits { get; }
	public Unit[] SecondPlayerUnits { get; }

	//TODO: change type of towers to tower
	public Tower BeginningPlayerTower { get; }
	public Tower SecondPlayerTower { get; }

	//TODO: when Tile Effects are implemented change <int> to <TileEffect>
	public List<int> TileEffects { get; }

	public BoardState()
	{
		BeginningPlayerUnits = new Unit[0];
		SecondPlayerUnits = new Unit[0];
		BeginningPlayerTower = null;
		SecondPlayerTower = null;
		TileEffects = new List<int>();
	}

	public BoardState(Unit[] beginningPlayerUnits, Unit[] secondPlayerUnits, Tower beginningPlayerTower, Tower secondPlayerTower)
	{
		BeginningPlayerUnits = beginningPlayerUnits;
		SecondPlayerUnits = secondPlayerUnits;
		BeginningPlayerTower = beginningPlayerTower;
		SecondPlayerTower = secondPlayerTower;
		TileEffects = new List<int>();
	}
}
