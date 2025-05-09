namespace Blok3Game.Engine.JSON;
public class MovementData : DataPacket
{
	public GameData GameData { get; set; }
	public int UnitId { get; set; }
	public int X { get; set; }
	public int Y { get; set; }

	public MovementData() : base()
	{
		EventName = "move";
	}


}
