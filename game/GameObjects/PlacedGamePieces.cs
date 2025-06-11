using Blok3Game.Engine;
using Blok3Game.GameStates;
using Blok3Game.Units;

public class PlacedGamePieces
{
    // variables
    public string SpriteName { get; set; }
    public Vector2Int GridPosition { get; set; }
    public bool IsTower { get; set; }
    public int UnitType { get; set; }
    public TeamColor Team { get; set; }
}

public class PlacedGamePieces2
{
    // variables
    public string SpriteName { get; set; }
    public Vector2Int GridPosition { get; set; }
    public bool IsTower { get; set; }
    public UnitType UnitType { get; set; }
    public TeamColor Team { get; set; }
}
