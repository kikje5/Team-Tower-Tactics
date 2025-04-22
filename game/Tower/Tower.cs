using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Blok3Game.Engine.GameObjects;
using System.Collections.Generic;
using System.ComponentModel;
using System;


public class Tower : SpriteGameObject
{
    private int TowerHP;
    private int defence;
    public Tower(Vector2 position, int towerHP, int defence ) : base("Images/Tower/tower")
    {
        TowerHP = towerHP;
        this.position = new Vector2(100f, 100f);
        this.TowerHP = towerHP;
    }
    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        base.Draw(gameTime, spriteBatch);
    }

}