using System;
using Blok3Game.Units;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Blok3Game.Engine.UI;

public static class InitiativeEntryTextureGenerator
{
	private static readonly Texture2D InitiativeEntryBackgroundTexture = GameEnvironment.AssetManager.GetSprite("Images/UI/InitiativeEntryBackground");
	private static readonly SpriteBatch SpriteBatch = GameEnvironment.instance.spriteBatch;

	public static Texture2D GenerateEntryTexture(Unit unit, Color color)
	{
		if (unit == null)
		{
			Console.Error.WriteLine("Unit is null");
			return null;
		}

		Texture2D unitTexture = unit.AliveSprite.Sprite;

		if (unitTexture == null)
		{
			Console.Error.WriteLine("Unit texture is null");
			return null;
		}

		RenderTarget2D EntryTexture = new RenderTarget2D(GameEnvironment.instance.GraphicsDevice, InitiativeEntryBackgroundTexture.Width, InitiativeEntryBackgroundTexture.Height);
		GameEnvironment.instance.GraphicsDevice.SetRenderTarget(EntryTexture);
		GameEnvironment.instance.GraphicsDevice.Clear(Color.Transparent);

		SpriteBatch.Begin();

		SpriteBatch.Draw(InitiativeEntryBackgroundTexture, new Rectangle(0, 0, InitiativeEntryBackgroundTexture.Width, InitiativeEntryBackgroundTexture.Height), color);
		SpriteBatch.Draw(unitTexture, new Rectangle(2, 2, 50, 50), Color.White);

		SpriteBatch.End();

		GameEnvironment.instance.GraphicsDevice.SetRenderTarget(null);

		return EntryTexture;
	}
}
