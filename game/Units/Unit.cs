using System;
using System.Numerics;
using Blok3Game.Engine.GameObjects;
using Microsoft.Xna.Framework.Graphics;

public class Unit : SpriteGameObject
{
    public UnitType UnitType;
    public Vector2 Position;
    private bool _isActive = true;
    private int _specialActionUsesLeft;
    //TODO: add array statuseffects
    public Unit(UnitType unitType) : base(unitType.Sprite, 0, "", 0, false)
    {
        UnitType = unitType;
    }
    public override void Update(Microsoft.Xna.Framework.GameTime gameTime)
    {
        base.Update(gameTime);
        SetInactive();
    }
    public override void Draw(Microsoft.Xna.Framework.GameTime gameTime, SpriteBatch spriteBatch)
    {
        base.Draw(gameTime, spriteBatch);
    }
    private void SetInactive()
    {
        if(UnitType.Health <= 0)
        {
            _isActive = false;
        }
    }
}
