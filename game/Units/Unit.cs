using System;
using System.Numerics;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine;
using Microsoft.Xna.Framework.Graphics;
using Blok3Game.GameStates;
using Blok3Game.Board;
using Microsoft.Xna.Framework;

namespace Blok3Game.Units;

public class Unit : SpriteGameObject
{
    public UnitType UnitType;
    public Vector2Int Position;
    private bool _isAlive = true;
    public bool IsAlive
    {
        get
        {
            return _isAlive;
        }

        set //Sets bool true/false and sets the sprite since the alive/dead sprite is always dependant on IsAlive
        {
            _isAlive = value; //Sets the value to true/false

            if (!_isAlive) //Checks the enemy alive status and changes the sprite based on it.
            {
                SpriteChanger(DeadSprite);
                return; //Ends the function
            }
            SpriteChanger(AliveSprite);
        }
    }
    private int _specialActionUsesLeft;
    public int CurrentHealth;
    private TeamColor _teamColor;
    public TeamColor TeamColor
    {
        get
        {
            return _teamColor;
        }

        set
        {
            _teamColor = value;
            DeadSprite = GraveStoneTextureGenerator.GenerateGraveStoneTexture(AliveSprite.Sprite, _teamColor == TeamColor.Blue ? Color.Blue : Color.Red);
            AliveSprite = SetSpriteColor(_teamColor);
            if (IsAlive) //Incase a unit's team is set while it is dead to prevent the wrong dead/alive sprite from being applied
            {
                sprite = AliveSprite; //Refreshes current sprite after team color is assigned (only if the unit is alive)
            }
            //TODO: test
        }
    }
    public SpriteSheet AliveSprite;
    public Texture2D DeadSprite;
    //TODO: add array status effects
    public Unit(UnitType unitType, Vector2Int position) : base(unitType.BlueSprite, 0, "", 0, false) //blue is default
    {
        UnitType = unitType;
        CurrentHealth = unitType.MaxHealth;
        _specialActionUsesLeft = unitType.SpecialActionUses;
        Position = position;
        AliveSprite = sprite;
        //DeadSprite = new SpriteSheet("Images/Units/placeholder", 0);
        DeadSprite = GraveStoneTextureGenerator.GenerateGraveStoneTexture(AliveSprite.Sprite, Color.White);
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
        if (targetUnit.CurrentHealth <= 0)
        {
            targetUnit.IsAlive = false;
        }
    }

    public bool Attack(Tower targetTower) //overload for tower
    {
        if (CheckIfAttackTargetIsValid(targetTower))
        {
            ApplyDamage(targetTower);
            return true; //action has been taken because target was in range
        }
        return false; //action could not be taken because target was out of range
    }

    private void ApplyDamage(Tower targetTower)
    {
        int damageDealt = UnitType.Damage - targetTower.Defence;
        if (damageDealt > 0) //to prevent negative damage from healing target unit
        {
            targetTower.TowerCurrentHP -= damageDealt;
        }
        if (targetTower.TowerCurrentHP <= 0)
        {
            targetTower.IsAlive = false;
        }
    }

    public bool CheckIfAttackTargetIsValid(Unit targetUnit) //checks if the target is valid
    {
        return CheckAttackRange(targetUnit) && targetUnit.IsAlive && !(TeamColor == targetUnit.TeamColor);
    }

    public bool CheckIfAttackTargetIsValid(Tower targetTower) //checks if the target is valid
    {
        return CheckAttackRange(targetTower) && !(TeamColor == targetTower.TeamColor);
    }

    private bool CheckAttackRange(Unit targetUnit)
    {
        return Vector2Int.Distance(Position, targetUnit.Position) <= UnitType.AttackRange;
    }

    private bool CheckAttackRange(Tower targetTower) //Overload tower
    {
        //TODO: Uncomment the code after a tower class has been added
        return Vector2Int.Distance(Position, targetTower.GridPosition) <= UnitType.AttackRange;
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

    public void SpriteChanger(SpriteSheet newSprite)
    {
        sprite = newSprite;
    }

    public void SpriteChanger(Texture2D newSprite)
    {
        sprite = new SpriteSheet(newSprite);
    }

    private SpriteSheet SetSpriteColor(TeamColor _teamColor)
    {
        if (_teamColor == TeamColor.Blue)
        {
            return new SpriteSheet(UnitType.BlueSprite);
        }
        else
        {
            return new SpriteSheet(UnitType.RedSprite);
        }
    }
}
