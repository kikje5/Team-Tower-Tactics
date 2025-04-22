using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Blok3Game.Engine.GameObjects;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using System.ComponentModel;
using System;


public class Tower : SpriteGameObject
{
    private float TowerHP = 15f;
    public int Defence;
    private Vector2 Position;
    public Tower(Vector2 position, float towerHP, int defence) : base("Images/Towers/tower")
    {
        Position = position;
        TowerHP = towerHP;
        Defence = defence;
        Origin = new Vector2(Sprite.Width / 2, Sprite.Height / 2);
        // IsMouseVisible = true;
    }
    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        var mouseState = Mouse.GetState();
        position = new Vector2(mouseState.X, mouseState.Y);
        position = new Vector2(mouseState.X, mouseState.Y);

        base.Draw(gameTime, spriteBatch);
    }

}

// TODO: try fixing tower position to grid 
// TODO: add tower health bar
// TODO: link to mouse position for placement 