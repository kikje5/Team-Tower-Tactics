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
                for (int i = 0; i < CurrentStatusEffects.Length; i++)
                {
                    if (CurrentStatusEffects[i] == null)
                    {
                        return; //null means all the ones after are also null because of how the statusses work so we return, not break/continue
                    }
                    if (CurrentStatusEffects[i].EffectIndex == 0)
                    {
                        continue; //already removed
                    }

                    StatusRemover(CurrentStatusEffects[i]);
                }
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
            DeadSprite = new SpriteSheet(GraveStoneTextureGenerator.GenerateGraveStoneTexture(AliveSprite.Sprite, _teamColor == TeamColor.Blue ? Color.Blue : Color.Red), 1);
            AliveSprite = SetSpriteColor(_teamColor);
            if (IsAlive) //Incase a unit's team is set while it is dead to prevent the wrong dead/alive sprite from being applied
            {
                sprite = AliveSprite; //Refreshes current sprite after team color is assigned (only if the unit is alive)
            }
        }
    }
    public SpriteSheet AliveSprite;
    public SpriteSheet DeadSprite;
    //TODO: add array status effects
    public int StatusEffectsAmount = -1; //will become 0 for first effect
    public StatusEffect[] CurrentStatusEffects = new StatusEffect[20]; //Lazy for now :p
    public Unit(UnitType unitType, Vector2Int position) : base(unitType.Sprite, 0, "", 0, false)
    {
        UnitType = unitType;
        CurrentHealth = unitType.MaxHealth;
        _specialActionUsesLeft = unitType.SpecialActionMaxUses;
        Position = position;
        AliveSprite = sprite;
        DeadSprite = new SpriteSheet("Images/Units/placeholder", 0); //TODO: Replace placeholder with gravestone sprite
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

    public void ApplyDamage(int damageDealt)
    {
        CurrentHealth -= damageDealt;
        if (CurrentHealth <= 0)
        {
            IsAlive = false;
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
        int damageDealt = UnitType.Damage - targetTower.Defense;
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
        return Vector2Int.Distance(Position, targetTower.Position) <= UnitType.AttackRange;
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
        // if (_teamColor == TeamColor.Blue)
        // {
        //     return new SpriteSheet(UnitType.BlueSprite);
        // }
        // else
        // {
        //     return new SpriteSheet(UnitType.RedSprite);
        // }
        return new SpriteSheet(UnitType.Sprite);
    }

    public void SetCorrectSprite()
    {
        if (!IsAlive)
        {
            SpriteChanger(DeadSprite);
            return; //Ends the function
        }
        SpriteChanger(AliveSprite);
    }

    public void StatusDurationManaging() //function triggers once at end of turn
    {
        for (int i = 0; i < CurrentStatusEffects.Length; i++)
        {
            if (CurrentStatusEffects[i] == null)
            {
                return; //null means all the ones after are also null because of how the statusses work so we return, not break
            }
            CurrentStatusEffects[i].Duration--;
            if (CurrentStatusEffects[i].Duration <= 0)
            {
                StatusRemover(CurrentStatusEffects[i]);
            }
        }
    }

    public void StatusRemover(StatusEffect CurrentStatusEffects) //function triggers in StatusDurationManaging when the duration is over
    {
        CurrentStatusEffects.RemoveEffect(this);
        CurrentStatusEffects.EffectIndex = 0; //0 means inactive
    }
}
