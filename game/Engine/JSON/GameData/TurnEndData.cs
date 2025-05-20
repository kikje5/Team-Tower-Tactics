using Blok3Game.Engine.JSON;
using Blok3Game.GameStates;
using Blok3Game.Units; 

public class EndTurnPacket : DataPacket
{
    public TeamColor TeamColor;

    public EndTurnPacket() : base()
    {
        EventName = "EndTurn";
    }
}