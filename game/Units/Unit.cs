using System;
using System.Numerics;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine;
using Microsoft.Xna.Framework.Graphics;
namespace Blok3Game.Units;
public class Unit : SpriteGameObject
{
    public UnitType UnitType;
    public Vector2Int Position;
    private bool _isActive = true;
    private int _specialActionUsesLeft;
    public int CurrentHealth;
    //TODO: add array status effects
    public Unit(UnitType unitType, Vector2Int position) : base(unitType.Sprite, 0, "", 0, false)
    {
        UnitType = unitType;
        CurrentHealth = unitType.MaxHealth;
        _specialActionUsesLeft = unitType.SpecialActionUses;
        Position = position;
    }

    public override void Update(Microsoft.Xna.Framework.GameTime gameTime)
    {
        base.Update(gameTime);
        CheckDeath();
    }

    public override void Draw(Microsoft.Xna.Framework.GameTime gameTime, SpriteBatch spriteBatch)
    {
        base.Draw(gameTime, spriteBatch);
    }

    private void CheckDeath()
    {
        if (CurrentHealth <= 0)
        {
            _isActive = false;
        }
    }

    public bool Attack(Unit targetUnit) //This functions lowers the hp of the target unit, checking if a unit can be targeted will be done somewhere else
    {
        if (CheckIfAttackTargetIsValid(targetUnit)) //If the target is valid
        {
            ApplyDamage(targetUnit);
            return true; //action has been taken because target was in range and active, regardless of wether or not damage was dealt
        }
        return false; //the action could not be taken because target was out of range or the target was inactive
    }

    private void ApplyDamage(Unit targetUnit)
    {
        int damageDealt = UnitType.Damage - targetUnit.UnitType.Defense;
        if (damageDealt > 0) //to prevent negative damage from healing target unit
        {
            targetUnit.CurrentHealth -= damageDealt;
        }
    }

    public bool Attack() //overload for tower
    //TODO: Uncomment the code after a tower class has been added
    {
        if (CheckIfAttackTargetIsValid())
        {
            //TowerHP -= UnitType.Damage;
            return true; //action has been taken because target was in range
        }
        return false; //action could not be taken because target was out of range
    }

    public bool CheckIfAttackTargetIsValid(Unit targetUnit) //checks if the target is valid
    {
        return CheckAttackRange(targetUnit) && targetUnit._isActive;
    }

    public bool CheckIfAttackTargetIsValid() //checks if the target is valid
    {
        return CheckAttackRange();
    }

    private bool CheckAttackRange(Unit targetUnit)
    {
        return Vector2Int.Distance(Position, targetUnit.Position) <= UnitType.AttackRange;
    }

    private bool CheckAttackRange() //Overload tower
    {
        //TODO: Uncomment the code after a tower class has been added
        //if(Vector2.Distance(Position, Tower.Position) <= UnitType.AttackRange)
        //{
        return true; //Target can be attacked
        //}
        //else
        //{
        //    return false; //target can not be attacked
        //}
    }

    public bool Move(Vector2Int targetSpace)
    {
        if (CheckIfMovementTargetIsValid(targetSpace))
        {
            Position = targetSpace;
            return true; //movement action has been taken
        }
        return false; //movement action could not be taken because the target space was either to far away or occupied
    }

    public bool CheckIfMovementTargetIsValid(Vector2Int targetSpace)
    {
        return Vector2Int.Distance(Position, targetSpace) <= UnitType.Movement; //TODO: add a check to see if the space is empty
    }
}
