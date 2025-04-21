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
    //TODO: add array statuseffects
    public Unit(UnitType unitType) : base(unitType.Sprite, 0, "", 0, false)
    {
        UnitType = unitType;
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
        if(UnitType.Health <= 0)
        {
            _isActive = false;
        }
    }
    public bool Attack(Unit targetUnit) //This functions lowers the hp of the target unit, checking if a unit can be targeted will be done somewhere else
    {
        if(CheckAttackRange(targetUnit))
        {
            int damageDealt = UnitType.Damage - targetUnit.UnitType.Defence;
            if(damageDealt > 0)
            {
                targetUnit.UnitType.Health -= damageDealt;
            }
            return true; //action has been taken
        }
        else
        {
            return false; //the action could not be taken
        }
    }

    public bool Attack() //overload for tower
    {
        if(CheckAttackRange())
        {
            //TowerHP -= UnitType.Damage;
            return true; //action has been taken
        }
        else
        {
            return false; //action could not be taken
        }
    }
    public bool CheckAttackRange(Unit targetUnit)
    {
        if(Vector2.Distance(Position, targetUnit.Position) <= UnitType.AttackRange)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    public bool CheckAttackRange() //Overload tower
    {
        //if(Vector2.Distance(Position, Tower.Position) <= UnitType.AttackRange)
        //{
            return true;
        //}
        //else
        //{
        //    return false;
        //}
    }
    public bool Move(Vector2 targetSpace)
    {
        //TODO: add a check to see if the space is empty
        if(Vector2.Distance(Position, targetSpace) <= UnitType.Movement)
        {
            Position = targetSpace;
            return true; //movement action has been taken
        }
        else
        {
            return false; //movement action could not be taken
        }
    }
}
