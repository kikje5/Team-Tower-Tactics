using Blok3Game.Engine;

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
}
