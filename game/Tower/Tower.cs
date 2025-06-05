using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Blok3Game.Engine.GameObjects;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using System.ComponentModel;
using System;
using Blok3Game.Engine;
using Blok3Game.GameStates;


public class Tower : SpriteGameObject
{
    private int _towerMaxHP = 15;
    private int _towerCurrentHP = 15;
    public int Defense;
    public bool IsAlive = true;
    public TeamColor TeamColor;
    private Vector2Int _position;
    public Vector2Int Position
    {
        get { return _position; }
        set { _position = value; }
    }
    public int TowerMaxHP
    {
        get { return _towerMaxHP; }
        set { _towerMaxHP = value; }
    }
    public int TowerCurrentHP
    {
        get { return _towerCurrentHP; }
        set { _towerCurrentHP = value; }
    }
    public Tower(Vector2Int position, int towerHP, int defense, string towerSprite) : base(towerSprite)
    {
        _position = position;
        _towerMaxHP = towerHP;
        _towerCurrentHP = towerHP;
        Defense = defense;
        Origin = new Vector2(Sprite.Width / 2, Sprite.Height / 2);
        // IsMouseVisible = true;
    }
    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        //base.Draw(gameTime, spriteBatch);
    }

    public void ApplyDamage(int damage)
    {
        if (IsAlive)
        {
            _towerCurrentHP -= Math.Max(0, damage - Defense);
            if (_towerCurrentHP <= 0)
            {
                IsAlive = false;
            }
        }
    }

}

// TODO: try fixing tower position to grid
// TODO: add tower health bar
// TODO: link to mouse position for placement
