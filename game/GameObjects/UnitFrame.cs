using System.Collections.Generic;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.UI;
using Microsoft.Xna.Framework;
using Blok3Game.Units;
using Microsoft.Xna.Framework.Graphics;



public class UnitFrame : SpriteGameObject
{
    public UnitFrame(string assetName, int layer = 0, string id = "") : base(assetName, layer, id)
    {
        Scale = 1.5f;
        Origin = new Vector2(Width / 2, Height / 2);
        Position = new Vector2();
    }

}