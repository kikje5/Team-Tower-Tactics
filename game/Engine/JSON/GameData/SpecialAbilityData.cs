using Blok3Game.Engine.JSON;
using Blok3Game.GameStates;
using Blok3Game.Units;

public class SpecialAbilityPacket : DataPacket
{
    public GameData GameData { get; set; }
	public int AttackingUnitId { get; set; }
	public int X { get; set; }
	public int Y { get; set; }
    public SpecialAbilityPacket() : base()
    {
        EventName = "Special";
    }
}
