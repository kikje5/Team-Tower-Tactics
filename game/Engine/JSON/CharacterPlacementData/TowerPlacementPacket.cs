using Blok3Game.Engine.JSON;

public class TowerPlacementPakket : DataPacket
{
    public GameData GameData { get; set; }
    public PlacedGamePieces Tower { get; set; }

    public TowerPlacementPakket()
    {
        EventName = "TowerIsPlaced";
    }
}
