using Blok3Game.Board;
using Blok3Game.Engine;
using Blok3Game.GameStates;
namespace Blok3Game.Units;

public class SpecialActionInput
{
	public int AbilityUserID { get; set; }
	public Vector2Int[] Targets { get; set; }
	public BoardState BoardState { get; set; }

	public SpecialActionInput(int unitID, Vector2Int[] targets, BoardState boardState)
	{
		AbilityUserID = unitID;
		Targets = targets;
		BoardState = boardState;
	}
}