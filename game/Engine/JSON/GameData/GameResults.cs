using Blok3Game.Engine.JSON;
using Blok3Game.GameStates;


public class GameResultPacket : DataPacket
{
    public GameData GameData { get; set; }

    public  PlayerData PlayerData { get; set; }
    public string win { get; set; }

    public string gameOver { get; set; }

    public string draw { get; set; }

    public GameResultPacket() : base()
    {
        EventName = "GameResult";
    }
}
