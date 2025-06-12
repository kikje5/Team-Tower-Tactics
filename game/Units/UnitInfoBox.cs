
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.Helpers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public class UnitInfoBox
{
    private TextGameObject _healtInfoText;
    private TextGameObject _damageInfoText;
    private TextGameObject _defenceInfoText;
    private TextGameObject _specialUsesInfoText;
    private int _currentHPInfo;
    private int _maxHPInfo;
    private int _damageInfo;
    private int _defenceInfo;
    private int _specialUsesInfo;
    private int _width = 100;//
    private int _height = 100;
    private Vector2 _position;
    private Rectangle _box;
    private Texture2D _texture;
    public UnitInfoBox(
    int currentHPInfo,
    int maxHPInfo,
    int damageInfo,
    int defenceInfo,
    int specialUsesInfo,
    Vector2 position
    )
    {
        _currentHPInfo = currentHPInfo;
        _maxHPInfo = maxHPInfo;
        _damageInfo = damageInfo;
        _defenceInfo = defenceInfo;
        _specialUsesInfo = specialUsesInfo;
        _position = position;
        _box = new Rectangle((int)_position.X + 5 - _width / 4, (int)_position.Y - _height - 10, _width, _height); //the -10 is for a nicer pos. +5 is to make it look more centered

        _healtInfoText = new TextGameObject("Fonts/SpriteFont", 1, "usernameLabel"); //placeHolder
        _healtInfoText.Position = new Vector2(_box.X + 5, _box.Y + 10); //TODO: move text
        _healtInfoText.Color = Color.White;
        _healtInfoText.Text = "hp:" + _currentHPInfo + "/" + _maxHPInfo;

        _damageInfoText = new TextGameObject("Fonts/SpriteFont", 1, "usernameLabel"); //placeHolder
        _damageInfoText.Position = new Vector2(_box.X + 5, _box.Y + 30); //TODO: move text
        _damageInfoText.Color = Color.White;
        _damageInfoText.Text = "dmg:" + _damageInfo;

        _defenceInfoText = new TextGameObject("Fonts/SpriteFont", 1, "usernameLabel"); //placeHolder
        _defenceInfoText.Position = new Vector2(_box.X + 5, _box.Y + 50); //TODO: move text
        _defenceInfoText.Color = Color.White;
        _defenceInfoText.Text = "def:" + _defenceInfo;

        _specialUsesInfoText = new TextGameObject("Fonts/SpriteFont", 1, "usernameLabel"); //placeHolder
        _specialUsesInfoText.Position = new Vector2(_box.X + 5, _box.Y + 70); //TODO: move text
        _specialUsesInfoText.Color = Color.White;
        _specialUsesInfoText.Text = "special uses:" + _specialUsesInfo;

        GraphicsDevice graphicsDevice = GameEnvironment.instance.GraphicsDevice;
        _texture = new Texture2D(graphicsDevice, 1, 1);
        _texture.SetData(new[] { Color.Gray });
    }

    public void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        //DrawingHelper.DrawRectangle(_box, spriteBatch, Color.Gray); //Without fill
        spriteBatch.Draw(_texture, _box, Color.Gray); //With fill
        _healtInfoText.Draw(gameTime, spriteBatch);
        _damageInfoText.Draw(gameTime, spriteBatch);
        _defenceInfoText.Draw(gameTime, spriteBatch);
        _specialUsesInfoText.Draw(gameTime, spriteBatch);
    }
}
