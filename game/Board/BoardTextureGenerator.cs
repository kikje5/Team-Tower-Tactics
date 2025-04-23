using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Blok3Game.Engine;

namespace Blok3Game.Board;

public static class BoardTextureGenerator
{
	private static readonly Texture2D _evenTile = GameEnvironment.AssetManager.GetSprite("Images/Tiles/LightGrayTile");
	private static readonly Texture2D _oddTile = GameEnvironment.AssetManager.GetSprite("Images/Tiles/DarkGrayTile");

	public static Texture2D GenerateBoardTexture(Vector2Int boardSize, int tileSize)
	{
		return GenerateBoardTexture(boardSize.X, boardSize.Y, tileSize);
	}
	public static Texture2D GenerateBoardTexture(int width, int height, int tileSize)
	{
		GraphicsDevice graphicsDevice = GameEnvironment.instance.GraphicsDevice;
		SpriteBatch spriteBatch = GameEnvironment.instance.spriteBatch;

		RenderTarget2D BoardTexture = new RenderTarget2D(graphicsDevice, width * tileSize, height * tileSize);

		graphicsDevice.SetRenderTarget(BoardTexture);

		spriteBatch.Begin();
		for (int y = 0; y < height; y++)
		{
			for (int x = 0; x < width; x++)
			{
				Rectangle newTileRectangle = new Rectangle(x * tileSize, y * tileSize, tileSize, tileSize);
				if ((x + y) % 2 == 0)
				{
					spriteBatch.Draw(_evenTile, newTileRectangle, Color.White);
				}
				else
				{
					spriteBatch.Draw(_oddTile, newTileRectangle, Color.White);
				}
			}
		}
		spriteBatch.End();


		//reset the graphics device to draw on screen instead of the render target
		graphicsDevice.SetRenderTarget(null);

		//return the render target as a texture
		return BoardTexture;
	}
}
