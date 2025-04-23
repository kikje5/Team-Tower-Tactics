using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Blok3Game.Engine.GameObjects;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using System.ComponentModel;
using System;


public class Tower : SpriteGameObject
{
    private int _towerMaxHP { get; set; } = 15;
    private int _towerCurrentHP { get; set; } = 15;
    public int Defence;
    private Vector2 Position;
    public Tower(Vector2 position, int towerHP, int defence) : base("Images/Towers/tower")
    {
        Position = position;
        _towerMaxHP = towerHP;
        _towerCurrentHP = towerHP;
        Defence = defence;
        Origin = new Vector2(Sprite.Width / 2, Sprite.Height / 2);
        // IsMouseVisible = true;
    }
    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        base.Draw(gameTime, spriteBatch);
    }

}

// TODO: try fixing tower position to grid
// TODO: add tower health bar
// TODO: link to mouse position for placement
