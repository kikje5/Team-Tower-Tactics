using System;
using System.Numerics;
using Blok3Game.Engine.GameObjects;
using Microsoft.Xna.Framework.Graphics;

public class Unit : SpriteGameObject
{
    public UnitType unitType;
    public Vector2 position;
    private bool _isActive = true;
    private int _specialActionUsesLeft;
    //TODO: add array statuseffects
    public Unit(UnitType unitType) : base(unitType.sprite, 0, "", 0, false)
    {
        this.unitType = unitType;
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
        if(this.unitType.health <= 0)
        {
            _isActive = false;
        }
    }
}
