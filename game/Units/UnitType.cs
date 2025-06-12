
using System;
using Blok3Game.Engine.GameObjects;
namespace Blok3Game.Units;

public class UnitType
{
    public string Name;
    public string BlueSprite;
    public string RedSprite;
    public UnitCoreClass UnitCoreClass;
    public int Damage;
    public int MaxHealth;
    public int Defense;
    public int Initiative;
    public int Movement;
    public int ID;
    public int AttackRange;
    public int SpecialMoveRange;
    public SpecialAction SpecialAction;
    public int SpecialActionMaxUses;
    public int CheckCase;

    public UnitType
    (
    string name,
    string blueSprite,
    UnitCoreClass unitCoreClass,
    int damage,
    int health,
    int defense,
    int initiative,
    int movement,
    int attackRange,
    int specialMoveRange,
    SpecialAction specialAction,
    int specialActionMaxUses,
    int checkCase
    )
    {
        Name = name;
        BlueSprite = blueSprite;
        RedSprite = blueSprite;
        UnitCoreClass = unitCoreClass;
        Damage = damage;
        MaxHealth = health;
        Defense = defense;
        Initiative = initiative;
        Movement = movement;
        AttackRange = attackRange;
        SpecialMoveRange = specialMoveRange;
        SpecialAction = specialAction;
        SpecialActionMaxUses = specialActionMaxUses;
        CheckCase = checkCase;
    }

    public UnitType
    (
    string name,
    string blueSprite,
    string redSprite,
    UnitCoreClass unitCoreClass,
    int damage,
    int health,
    int defense,
    int initiative,
    int movement,
    int attackRange,
    int specialMoveRange,
    SpecialAction specialAction,
    int specialActionMaxUses,
    int checkCase,
    int id
    )
    {
        Name = name;
        BlueSprite = blueSprite;
        RedSprite = redSprite;
        UnitCoreClass = unitCoreClass;
        Damage = damage;
        MaxHealth = health;
        Defense = defense;
        Initiative = initiative;
        Movement = movement;
        AttackRange = attackRange;
        SpecialMoveRange = specialMoveRange;
        SpecialAction = specialAction;
        SpecialActionMaxUses = specialActionMaxUses;
        CheckCase = checkCase;
        ID = id;
    }
}
