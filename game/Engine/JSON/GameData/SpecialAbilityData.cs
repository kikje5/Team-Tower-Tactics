using Blok3Game.Engine;
using Blok3Game.Engine.JSON;
using Blok3Game.GameStates;
using Blok3Game.Units;

public class SpecialAbilityPacket : DataPacket
{
    public GameData GameData { get; set; }
    public int AbilityUserID { get; set; }
    public Vector2Int[] Targets { get; set; }
    public SpecialAbilityPacket() : base()
    {
        EventName = "Special";
    }
}
