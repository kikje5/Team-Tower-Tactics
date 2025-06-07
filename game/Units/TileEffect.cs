using Blok3Game.Engine;
using Blok3Game.Units;

public class TileEffect
{
    public int EffectIndex;
    public int Duration;
    public Vector2Int Position;
    public TileEffect(int effectIndex, int duration, Vector2Int position)
    {
        EffectIndex = effectIndex;
        Duration = duration;
        Position = position;
    }

    public void TriggerEffect(Unit target) //Applies the effects of the status (happens after status is added)
    {
        switch (EffectIndex)
        {
            case 0: //Status effect is inactive
                break;
            case 1: //FlameTile
                HandleFlameTileEffect(target);
                break;
        }
    }
    public void HandleFlameTileEffect(Unit unit)
    {
        if (unit.Position == Position)
        {
            unit.CurrentHealth -= 2;
            if (unit.CurrentHealth <= 0)
            {
                unit.IsAlive = false;
            }
        }
    }

    public void StatusDurationManaging() //function triggers once at end of turn
    {
        Duration--;
        if (Duration <= 0)
        {
            EffectIndex = 0;
        }

    }
}
