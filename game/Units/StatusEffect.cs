using System;
using System.Diagnostics;
using Blok3Game.Units;

public class StatusEffect
{
    public int EffectIndex;
    public int Duration;
    public int temp;
    public StatusEffect(int effectIndex, int duration)
    {
        EffectIndex = effectIndex;
        Duration = duration;
    }

    public void ApplyEffect(Unit self) //this will be given as parameter within the Unit class
    {
        switch (EffectIndex)
        {
            case 1: //Can not move for 1 turn
                temp = self.UnitType.Movement;
                self.UnitType.Movement = 0;
                break;
            case 2: // Can not take damage
                temp = self.UnitType.Defense;
                self.UnitType.Defense = 99999;
                break;
        }
    }

    public void RemoveEffect(Unit self)
    {
        switch (EffectIndex)
        {
            case 1: // Can not move for 1 turn
                self.UnitType.Movement = temp;
                break;
            case 2: // Can not take damage
                self.UnitType.Defense = temp;
                break;
        }
    }
}
