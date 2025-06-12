using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.Helpers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public class TowerInfoBox
{
    private TextGameObject _healtInfoText;
    private int _currentHPInfo;
    private int _maxHPInfo;
    private int _width = 75;
    private int _height = 25;
    private Vector2 _position;
    private Rectangle _box;//
    private Texture2D _texture;
    public TowerInfoBox(
    int currentHPInfo,
    int maxHPInfo,
    Vector2 position
    )
    {
        _currentHPInfo = currentHPInfo;
        _maxHPInfo = maxHPInfo;
        _position = position;
        _box = new Rectangle((int)_position.X + 5 - _width / 4, (int)_position.Y - _height - 10, _width, _height); //the -10 is for a nicer pos. +5 is to make it look more centered

        _healtInfoText = new TextGameObject("Fonts/SpriteFont", 1, "usernameLabel"); //placeHolder
        _healtInfoText.Position = new Vector2(_box.X + 10, _box.Y + 2); //TODO: move text
        _healtInfoText.Color = Color.White;
        _healtInfoText.Text = "hp:" + _currentHPInfo + "/" + _maxHPInfo;

        GraphicsDevice graphicsDevice = GameEnvironment.instance.GraphicsDevice;
        _texture = new Texture2D(graphicsDevice, 1, 1);
        _texture.SetData(new[] { Color.Gray });
    }

    public void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        //DrawingHelper.DrawRectangle(_box, spriteBatch, Color.Gray); //Without fill
        spriteBatch.Draw(_texture, _box, Color.Gray); //With fill
        _healtInfoText.Draw(gameTime, spriteBatch);
    }
}
