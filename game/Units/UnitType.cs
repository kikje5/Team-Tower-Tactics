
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
    public Action<GameObjectList> SpecialAction;
    public int SpecialActionUses;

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
    Action<GameObjectList> specialAction,
    int id
    )
    {
        Name = name;
        BlueSprite = blueSprite; //default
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
        SpecialActionUses = 1;
        ID = id;
    }
}
