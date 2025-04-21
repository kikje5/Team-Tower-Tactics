using System;
using System.Numerics;
using Blok3Game.Engine.GameObjects;

public class Unit : GameObject
{
    public UnitType unitType;
    public Vector2 position;
    private bool _isActive;
    private int _specialActionUsesLeft;
    //TODO: add array statuseffects
    public Unit(UnitType unitType) : base()
    {
        this.unitType = unitType;
    }

}
