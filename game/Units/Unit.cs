using System;
using System.Numerics;
using Blok3Game.Engine.GameObjects;
using Microsoft.Xna.Framework.Graphics;

public class Unit : SpriteGameObject
{
    public UnitType UnitType;
    public Vector2 Position;
    private bool _isActive = true;
    private int _specialActionUsesLeft;
    public int CurrentHealth;
    //TODO: add array statuseffects
    public Unit(UnitType unitType) : base(unitType.Sprite, 0, "", 0, false)
    {
        UnitType = unitType;
        CurrentHealth = unitType.MaxHealth;
    }
    public override void Update(Microsoft.Xna.Framework.GameTime gameTime)
    {
        base.Update(gameTime);
        SetInactive();
    }
    public override void Draw(Microsoft.Xna.Framework.GameTime gameTime, SpriteBatch spriteBatch)
    {
        base.Draw(gameTime, spriteBatch);
    }
    private void SetInactive()
    {
        if(CurrentHealth <= 0)
        {
            _isActive = false;
        }
    }
    public bool Attack(Unit targetUnit) //This functions lowers the hp of the target unit, checking if a unit can be targeted will be done somewhere else
    {
        if(CheckIfAttackTargetIsValid(targetUnit)) //If the target is valid
        {
            int damageDealt = UnitType.Damage - targetUnit.UnitType.Defence;
            if(damageDealt > 0) //to prevent negative damage from healing target unit
            {
                targetUnit.CurrentHealth -= damageDealt;
            }
            return true; //action has been taken because target was in range and active, regardless of wheter or not damage was dealt
        }
        else
        {
            return false; //the action could not be taken because target was out of range or the target was inactive
        }
    }
    public bool Attack() //overload for tower
    //TODO: Uncomment the code after a tower class has been added
    {
        if(CheckIfAttackTargetIsValid())
        {
            //TowerHP -= UnitType.Damage;
            return true; //action has been taken because target was in range
        }
        else
        {
            return false; //action could not be taken because target was out of range
        }
    }
    public bool CheckIfAttackTargetIsValid(Unit targetUnit) //checks if the target is valid
    {
        if(CheckAttackRange(targetUnit) && targetUnit._isActive)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    public bool CheckIfAttackTargetIsValid() //checks if the target is valid
    {
        if(CheckAttackRange())
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    private bool CheckAttackRange(Unit targetUnit)
    {
        if(Vector2.Distance(Position, targetUnit.Position) <= UnitType.AttackRange)
        {
            return true; //Target can be attacked
        }
        else
        {
            return false; //target can not be attacked
        }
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
    public bool Move(Vector2 targetSpace)
    {
        //TODO: add a check to see if the space is empty
        if(CheckIfMovementTargetIsValid(targetSpace))
        {
            Position = targetSpace;
            return true; //movement action has been taken
        }
        else
        {
            return false; //movement action could not be taken because the target space was either to far away or occupied
        }
    }
    public bool CheckIfMovementTargetIsValid(Vector2 targetSpace)
    {
        if(Vector2.Distance(Position, targetSpace) <= UnitType.Movement)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    public bool PlaceUnit(Vector2 targetSpace)
    //This is the function for the initial unit placing phase
    //I am not sure if we want a PlaceUnit function in the unit class, but just incase we do i made one
    {
        if(CheckIfPlacementTargetIsValid(targetSpace))
        {
        Position = targetSpace;
        return true; //the unit has been placed down
        }
        else
        {
            return false; //unit could not be placed down because the target space either wasnt empty or not in the 2 starting placement rows
        }
    }
    public bool CheckIfPlacementTargetIsValid(Vector2 targetSpace)
    //TODO: Make the code that checks if the unit can be placed down
    {
        //if(targetSpace is empty and in the rows you can place units)
        return true;
    }
    //else return false because the option is not valid
}
