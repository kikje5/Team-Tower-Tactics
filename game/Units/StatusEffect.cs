using System;
using System.Diagnostics;
using Blok3Game.Units;

public class StatusEffect
{
    public int EffectIndex;
    public int Duration;
    private int _temp;
    private bool _tempIsStored = false;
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
                StoreTemp(self.UnitType.Movement);
                self.UnitType.Movement = 0;
                break;
            case 2: // Can not take damage
                StoreTemp(self.UnitType.Defense);
                self.UnitType.Defense = 99999;
                break;
        }
    }

    public void RemoveEffect(Unit self) //undoes the effect of the status
    {
        switch (EffectIndex)
        {
            case 0: //status effect is inactive
                break;
            case 1: // Can not move for 1 turn
                self.UnitType.Movement = _temp;
                break;
            case 2: // Can not take damage
                self.UnitType.Defense = _temp;
                break;
        }
        EffectIndex = 0; //0 means inactive
    }

    public void StoreTemp(int storedValue)
    {
        if (!_tempIsStored)
        {
            _temp = storedValue;
            _tempIsStored = true;
        }
    }
}
