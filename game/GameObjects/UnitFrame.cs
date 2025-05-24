using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Blok3Game.Engine.GameObjects;


public class UnitFrame : SpriteGameObject
{
    public UnitFrame(int layer = 0, string id = "", Vector2 Position) : base("Images/UI/UnitButtons/UnitFrame", layer, id)
    {
        Scale = 1.5f;
        Origin = new Vector2(Width / 2, Height / 2);
        Position = new Vector2();
    }
    
}