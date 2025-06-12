using Blok3Game.Engine.JSON;

public class PlayerIsReadyPakket : DataPacket
{
    public GameData GameData { get; set; }
    public bool PlayerIsReady { get; set; }
    public bool IsBeginningPlayer { get; set; }

    public PlayerIsReadyPakket()
    {
        EventName = "PlayerIsReady";
    }
}
