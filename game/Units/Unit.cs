using System;
using System.Numerics;
using Blok3Game.Engine.GameObjects;
using Microsoft.Xna.Framework.Graphics;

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

    public override void Update(Microsoft.Xna.Framework.GameTime gameTime)
    {
        base.Update(gameTime);
    }
    public override void Draw(Microsoft.Xna.Framework.GameTime gameTime, SpriteBatch spriteBatch)
    {
        base.Draw(gameTime, spriteBatch);
    }
}
