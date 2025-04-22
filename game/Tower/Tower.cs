using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Blok3Game.Engine.GameObjects;
using System.Collections.Generic;
using System.ComponentModel;
using System;


public class Tower : SpriteGameObject
{
    private float TowerHP = 15f;
    public int defence;
    private Vector2 Position;
    public Tower(Vector2 position, float towerHP, int defence ) : base("Images/Towers/tower")
    {
        Position = position;
        TowerHP = towerHP;
        this.position = new Vector2(100f, 100f);
        this.TowerHP = towerHP;
        this.defence = defence;
        Origin = new Vector2(Sprite.Width / 2, Sprite.Height / 2);
    }
    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        base.Draw(gameTime, spriteBatch);
    }

}

// TODO: try fixing tower position to grid 
// TODO: add tower health bar
// TODO: link to mouse position for placement 