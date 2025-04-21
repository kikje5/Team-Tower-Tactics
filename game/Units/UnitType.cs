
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
    public UnitType(string name, string sprite, UnitCore unitCore, int damage, int health, int defence, int initiative, int movement, int attackRange, int specialMoveRange)
    {
        this.name = name;
        this.sprite = sprite;
        this.unitCore = unitCore;
        this.damage = damage;
        this.health = health;
        this.defence = defence;
        this.initiative = initiative;
        this.movement = movement;
        this.attackRange = attackRange;
        this.specialMoveRange = specialMoveRange;
    }

}
