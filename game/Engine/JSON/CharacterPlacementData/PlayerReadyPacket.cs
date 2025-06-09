using Blok3Game.Engine.JSON;

public class PlayerIsReadyPakket : DataPacket
{
    public GameData GameData { get; set; }
    public bool PlayerIsReady;
    public bool IsBeginningPlayer;

    public PlayerIsReadyPakket()
    {
        EventName = "PlayerIsReady";
    }
}
