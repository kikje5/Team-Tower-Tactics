using System;
using System.Diagnostics;
using Blok3Game.Units;

public class StatusEffect
{
    public int EffectIndex;
    public int Duration;
    public StatusEffect(int effectIndex, int duration)
    {
        EffectIndex = effectIndex;
        Duration = duration;
    }

    public void ApplyEffect(Unit self) //Applies the effects of the status (happens after status is added)
    {
        switch (EffectIndex)
        {
            case 0: //Status effect is inactive
                break;
            case 1: //Can not move for 1 turn
                self.UnitType.Movement -= 99999;
                break;
            case 2: // Can not take damage
                self.UnitType.Defense += 99999;
                break;
            case 3: // Moves slower
                self.UnitType.Movement -= 1;
                break;
        }
    }

    public void RemoveEffect(Unit self) //undoes the effect of the status (Happens when the Status duration is 0)
    {
        switch (EffectIndex)
        {
            case 0: //status effect is inactive
                break;
            case 1: // Can not move for 1 turn
                self.UnitType.Movement += 99999;
                break;
            case 2: // Can not take damage
                self.UnitType.Defense -= 99999;
                break;
            case 3: // Moves slower
                self.UnitType.Movement += 1;
                break;
            case 4: // For skeletons summoned by wizards, will kill the skeleton when its been around for to long
                self.CurrentHealth = -99999;
                self.IsAlive = false;
                break;
        }
        EffectIndex = 0; //0 means inactive
    }
}
