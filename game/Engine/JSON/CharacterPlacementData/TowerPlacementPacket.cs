using Blok3Game.Engine.JSON;

public class TowerPlacementPakket : DataPacket
{
    public PlacedGamePieces Tower { get; set; }

    public TowerPlacementPakket()
    {
        EventName = "towerIsPlaced";
    }
}
