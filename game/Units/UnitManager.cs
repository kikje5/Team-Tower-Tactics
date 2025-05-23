using System;
using System.Collections.Generic;
using Blok3Game.Engine;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.JSON;

namespace Blok3Game.Units;

public class UnitManager
{
    public List<UnitType> UnitsList = new List<UnitType>();
    public UnitType Kamikaze;
    public UnitType FireFoot;
    public UnitType Assasin;
    public UnitType Teleporter;
    public UnitType Golem;
    public UnitType Yeti;
    public UnitType KnightGuy;
    public UnitType TileInterupter;
    public UnitType Wizard;
    public UnitType GreekGod;
    //public Dictionary<string, Action<GameObjectList>> SpecialKamikaze;
    public event Action<GameObjectList> SpecialKamikaze;

    public UnitManager()
    {
        //name, sprite, core, damage, health, defence, initiative, movement, attackrange, specialrange, special
        Kamikaze = new UnitType("kamikaze", "Images/Units/BlueKamikaze", UnitCoreClass.Attack, 15, 5, 0, 20, 3, 1, 1, SpecialKamikaze);
        FireFoot = new UnitType("FireFoot", null, UnitCoreClass.Attack, 15, 8, 0, 17, 3, 1, 1, null);
        Assasin = new UnitType("Assasin", null, UnitCoreClass.Attack, 15, 6, 0, 18, 3, 1, 3, null);
        Teleporter = new UnitType("Teleporter", null, UnitCoreClass.Attack, 10, 8, 0, 19, 4, 1, 1, null);

        Golem = new UnitType("Golem", null, UnitCoreClass.Defence, 5, 20, 5, 8, 1, 1, 1, null);
        Yeti = new UnitType("Yeti", null, UnitCoreClass.Defence, 5, 20, 5, 6, 1, 1, 1, null);
        KnightGuy = new UnitType("KnightGuy", "Images/Units/RedKnight", UnitCoreClass.Defence, 10, 20, 5, 5, 2, 1, 1, null);

        TileInterupter = new UnitType("TileInterupter", null, UnitCoreClass.Support, 5, 13, 2, 13, 2, 1, 1, null);
        Wizard = new UnitType("Wizard", null, UnitCoreClass.Support, 5, 12, 2, 12, 1, 1, 1, null);
        GreekGod = new UnitType("GreekGod", null, UnitCoreClass.Support, 5, 12, 2, 11, 2, 1, 2, null);
        //All units currently only have an attack range of 1
        //Sprites are null for now
        //special ability range is 1 and the ability is null for now

        UnitsList.Add(Kamikaze);
        UnitsList.Add(FireFoot);
        UnitsList.Add(Assasin);
        UnitsList.Add(Teleporter);

        UnitsList.Add(Golem);
        UnitsList.Add(Yeti);
        UnitsList.Add(KnightGuy);

        UnitsList.Add(TileInterupter);
        UnitsList.Add(Wizard);
        UnitsList.Add(GreekGod);
    }

    private bool KamikazeAbility(Unit self, Unit target)
    {
        if (SpecialAbilityCheck(self, target))
        {
            self.CurrentHealth = 0;
            self.IsAlive = false;

            target.CurrentHealth = 0;
            target.IsAlive = false;

            return true;
        }
        return false;
    }

    private bool KnightAbility(Unit self, Unit target)
    {
        if (SpecialAbilityCheck(self, target))
        {
            target.StatusEffectsAmount++;
            target.CurrentStatusEffects[target.StatusEffectsAmount] = new StatusEffect(1, 2);
            target.CurrentStatusEffects[target.StatusEffectsAmount].ApplyEffect(target);
            return true;
        }
        return false;
    }

    private void GreekGodAbility(Unit self, Unit[] teamUnits)
    {
        for (var i = 0; i < teamUnits.Length; i++)
        {
            if (Vector2Int.Distance(self.Position, teamUnits[i].Position) <= self.UnitType.SpecialMoveRange && teamUnits[i].IsAlive) //not 3x3 but nearbye
            {
                teamUnits[i].CurrentHealth += 10;
                teamUnits[i].StatusEffectsAmount++;
                teamUnits[i].CurrentStatusEffects[teamUnits[i].StatusEffectsAmount] = new StatusEffect(3, 2);
                teamUnits[i].CurrentStatusEffects[teamUnits[i].StatusEffectsAmount].ApplyEffect(teamUnits[i]);
            }
        }
    }

    private void YetiAbility(Unit self, Unit[] enemyUnits)
    {
        for (var i = 0; i < enemyUnits.Length; i++)
        {
            if (Vector2Int.Distance(self.Position, enemyUnits[i].Position) <= self.UnitType.SpecialMoveRange && enemyUnits[i].IsAlive) //not 3x3 but nearbye
            {
                enemyUnits[i].CurrentHealth += 10;
            }
        }
    }

    private void GolemAbility(Unit self)
    {
        self.StatusEffectsAmount++;
        self.CurrentStatusEffects[self.StatusEffectsAmount] = new StatusEffect(2, 1);
        self.CurrentStatusEffects[self.StatusEffectsAmount].ApplyEffect(self);
    }


    private bool SpecialAbilityCheck(Unit self, Unit target)
    {
        return Vector2Int.Distance(self.Position, target.Position) <= self.UnitType.SpecialMoveRange && !(self.TeamColor == target.TeamColor);
    }
}
