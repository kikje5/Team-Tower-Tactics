using Blok3Game.Engine;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.UI;
using Microsoft.Xna.Framework;
using Blok3Game.Engine.Settings;

namespace Blok3Game.GameStates;

public class SettingsScreen : GameObjectList
{

	Button masterVolumeButton;
	Button musicVolumeButton;
	Button sfxVolumeButton;
	Button backButton;
	TextGameObject settingsTitleText;
	public SettingsScreen()
	{
		int ButtonWidth = 256;
		int ButtonHeight = ButtonWidth / 4;

		int ButtonSpacing = ButtonHeight + 32;
		int ButtonYStart = 128 + 64;
		int centerX = 480 - ButtonWidth / 2;
		//int ButtonX1 = centerX/* - ButtonWidth / 2 - 64*/;
		int ButtonX2 = centerX /*+ ButtonWidth / 2 + 64*/;

		float buttonSize = 1f;

		settingsTitleText = new TextGameObject("Fonts/SpriteFont@20px");
		settingsTitleText.Text = "Settings";
		settingsTitleText.Position = new Vector2(centerX + 32, 128);
		Add(settingsTitleText);

		masterVolumeButton = new Button(new Vector2(ButtonX2, ButtonYStart), buttonSize, "MenuButton");
		masterVolumeButton.Text = "Master Volume: " + GlobalSettingsManager.MasterVolume;
		masterVolumeButton.Clicked += (sender) =>
		{
			GlobalSettingsManager.MasterVolume += 10;
			masterVolumeButton.Text = "Master Volume: " + GlobalSettingsManager.MasterVolume;
		};
		Add(masterVolumeButton);

		musicVolumeButton = new Button(new Vector2(ButtonX2, ButtonYStart + ButtonSpacing * 1), buttonSize, "MenuButton");
		musicVolumeButton.Text = "Music Volume: " + GlobalSettingsManager.MusicVolume;
		musicVolumeButton.Clicked += (sender) =>
		{
			GlobalSettingsManager.MusicVolume += 10;
			musicVolumeButton.Text = "Music Volume: " + GlobalSettingsManager.MusicVolume;
		};
		Add(musicVolumeButton);

		sfxVolumeButton = new Button(new Vector2(ButtonX2, ButtonYStart + ButtonSpacing * 2), buttonSize, "MenuButton");
		sfxVolumeButton.Text = "SFX Volume: " + GlobalSettingsManager.SFXVolume;
		sfxVolumeButton.Clicked += (sender) =>
		{
			GlobalSettingsManager.SFXVolume = GlobalSettingsManager.SFXVolume + 10;
			sfxVolumeButton.Text = "SFX Volume: " + GlobalSettingsManager.SFXVolume;
		};
		Add(sfxVolumeButton);

		backButton = new Button(new Vector2(centerX, ButtonYStart + ButtonSpacing * 3), buttonSize, "MenuButton");
		backButton.Text = "Go Back";
		backButton.Clicked += (sender) => GameEnvironment.GameStateManager.SwitchTo(GameStateManager.TITLE_SCREEN);
		Add(backButton);
	}
}