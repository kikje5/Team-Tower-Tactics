using System;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Units;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Blok3Game.Engine;

public static class GraveStoneTextureGenerator
{
	private static readonly Texture2D GraveStoneBackgroundTexture = GameEnvironment.AssetManager.GetSprite("Images/Units/GraveStoneBackground");
	private static readonly Texture2D GraveStoneTexture = GameEnvironment.AssetManager.GetSprite("Images/Units/GraveStone");
	private static readonly SpriteBatch SpriteBatch = GameEnvironment.instance.spriteBatch;

	public static Texture2D GenerateGraveStoneTexture(Texture2D unitTexture, Color color)
	{
		if (unitTexture == null)
		{
			Console.Error.WriteLine("Unit texture is null");
			return null;
		}
		int width = GraveStoneTexture.Width;
		int height = GraveStoneTexture.Height;
		RenderTarget2D EntryTexture = new RenderTarget2D(GameEnvironment.instance.GraphicsDevice, width, height);
		GameEnvironment.instance.GraphicsDevice.SetRenderTarget(EntryTexture);
		GameEnvironment.instance.GraphicsDevice.Clear(Color.Transparent);

		SpriteBatch.Begin();

		SpriteBatch.Draw(GraveStoneTexture, Vector2.Zero, Color.White);
		SpriteBatch.Draw(GraveStoneBackgroundTexture, Vector2.Zero, color);
		SpriteBatch.Draw(unitTexture, new Vector2(24, 40), Color.White);

		SpriteBatch.End();

		GameEnvironment.instance.GraphicsDevice.SetRenderTarget(null);

		return EntryTexture;
	}
}
