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
}
