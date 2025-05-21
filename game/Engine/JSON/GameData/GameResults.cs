using Blok3Game.Engine.JSON;
using Blok3Game.GameStates;


public class GameResultPacket : DataPacket
{
    public GameData GameData { get; set; }

    public  PlayerData PlayerData { get; set; }
    public bool win { get; set; }

    public bool gameOver { get; set; }

    public bool draw { get; set; }

    public GameResultPacket() : base()
    {
        EventName = "GameResult";
    }
}
