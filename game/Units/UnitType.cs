
using System;

public class UnitType
{
    public string name;
    public string sprite;
    public UnitCore unitCore;
    public int damage;
    public int health;
    public int defence;
    public int initiative;
    public int movement;
    public int attackRange;
    public int specialMoveRange;
    //TODO: Add Action<GameScene Game> Special Action
    public UnitType(string name)
    {
        this.name = name;
    }

}
