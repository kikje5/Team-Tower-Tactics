using Blok3Game.Engine.JSON;
using Blok3Game.GameStates;
using Blok3Game.Units;
public class UnitsSelectedPacket : DataPacket
{
    public UnitsSelectedPacket()
    {
        EventName = "UnitsSelected";
    }
}