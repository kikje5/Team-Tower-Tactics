using Blok3Game.Engine.JSON;
using Blok3Game.GameStates;
using Blok3Game.Units;

public class AttackPacket : DataPacket
{
    public TeamColor TeamColor;
    public Unit AttackedUnit;
    public Tower AttackedTower;
    public int HealthAfterAttack;
    public bool AttackedUnitIsAlive;
    public bool AttackedTowerIsAlive;
    public AttackPacket() : base()
    {
        EventName = "Attack";
    }
}
