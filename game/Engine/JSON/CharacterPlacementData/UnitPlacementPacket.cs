using System.Collections.Generic;
using Blok3Game.Engine.JSON;

public class UnitPlacementPakket : DataPacket
{
    public GameData GameData { get; set; }
    public List<PlacedGamePieces> Units { get; set; }

    public UnitPlacementPakket()
    {
        EventName = "UnitIsPlaced";
    }
}
