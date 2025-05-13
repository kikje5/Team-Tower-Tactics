using System;
using Blok3Game.Engine;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.Helpers;
using Blok3Game.Units;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Linq;

namespace Blok3Game.Board;
public class GameBoard : GameObject
{
	public int TileSize = 52;
	private int _unitSize = 48;
	public Vector2Int BoardSize { get; } = new Vector2Int(8, 8);
	private Vector2Int _unitTileOffset;
	private Texture2D _boardTexture { get; }
	private Vector2Int _position { get; set; }
	private Rectangle _boardRectangle { get; set; }
	private BoardState _boardState { get; set; }

	public GameBoard(BoardState startingBoardState)
	{
		_boardTexture = BoardTextureGenerator.GenerateBoardTexture(BoardSize, TileSize);
		_boardState = startingBoardState;

		SetPosition(new Vector2Int(0, 0));

		_unitTileOffset = new Vector2Int((TileSize - _unitSize) / 2, (TileSize - _unitSize) / 2);
	}

	public override void Update(GameTime gameTime) {/*Board doesn't do anything every frame*/ }

	public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
	{
		spriteBatch.Draw(_boardTexture, _boardRectangle, Color.White);

		DrawBoardState(gameTime, spriteBatch);
	}

	public override void HandleInput(InputHelper inputHelper)
	{
		//TODO: handle input
	}

	public override void Reset() { }

	public void SetPosition(Vector2Int new_position)
	{
		_position = new_position;
		_boardRectangle = new Rectangle(_position.X, _position.Y, _boardTexture.Width, _boardTexture.Height);
	}

	public void SetStartingBoardState(BoardState startingBoardState)
	{
		_boardState = startingBoardState;
	}

	private void DrawBoardState(GameTime gameTime, SpriteBatch spriteBatch)
	{
		//Draw Units
		Unit[] myUnits = _boardState.MyUnits;
		Unit[] opponentUnits = _boardState.OpponentUnits;
		Tower myTower = _boardState.MyTower;
		Tower opponentTower = _boardState.OpponentTower;
		for (int i = 0; i < myUnits.Length; i++)
		{
			Unit unit = myUnits?[i];
			DrawUnit(unit, spriteBatch);
		}

		for (int i = 0; i < opponentUnits.Length; i++)
		{
			Unit unit = opponentUnits?[i];
			DrawUnit(unit, spriteBatch);
		}
		//Draw Tower
		DrawTower(myTower, spriteBatch);
		DrawTower(opponentTower, spriteBatch);
		//Draw Tile Effects
	}

	private void DrawUnit(Unit unit, SpriteBatch spriteBatch)
	{
		if (unit == null)
		{
			return;
		}
		//unit.SetCorrectSprite(); //Sets the sprite of unit to the dead/alive sprite based on the IsAlive bool
		//(the reason for putting it here instead of where the IsAlive bool changes(ApplyDamage function) is because of packets,
		//The packets will apply the IsAlive bool, but not the correct sprite, causing clients to see the wrong sprite)
		Texture2D sprite = unit.Sprite.Sprite;
		Vector2Int gridPosition = unit.Position;
		Vector2Int screenPosition = GridPositionToScreenPosition(gridPosition) + _unitTileOffset;
		Rectangle unitRectangle = new Rectangle(screenPosition.X, screenPosition.Y, _unitSize, _unitSize);

		spriteBatch.Draw(sprite, unitRectangle, Color.White);
	}

	private void DrawTower(Tower tower, SpriteBatch spriteBatch)
	{
		if (tower == null || !tower.IsAlive)
		{
			return;
		}
		Texture2D sprite = tower.Sprite.Sprite;
		Vector2Int gridPosition = tower.Position;
		Vector2Int screenPosition = GridPositionToScreenPosition(gridPosition) + _unitTileOffset;
		Rectangle unitRectangle = new Rectangle(screenPosition.X, screenPosition.Y, _unitSize, _unitSize);

		spriteBatch.Draw(sprite, unitRectangle, Color.White);
	}

	public Vector2Int GridPositionToScreenPosition(Vector2Int gridPosition)
	{
		return _position + new Vector2Int(gridPosition.X * TileSize, gridPosition.Y * TileSize);
	}

	public Vector2Int ScreenPositionToGridPosition(Vector2 screenPosition)
	{
		return new Vector2Int((int)((screenPosition.X - _position.X) / TileSize), (int)((screenPosition.Y - _position.Y) / TileSize));
	}

	public Vector2Int[] GetReachableSquares(Vector2Int position, int Range)
	{
		List<Vector2Int> reachableSquares = new List<Vector2Int>();

		for (int x = 0; x <= BoardSize.X; x++)
		{
			for (int y = 0; y <= BoardSize.Y; y++)
			{
				Vector2Int gridPosition = new Vector2Int(x, y);
				if (IsSquareOccupied(gridPosition))
				{
					continue;
				}
				if (gridPosition != position && Vector2Int.Distance(position, gridPosition) <= Range)
				{
					reachableSquares.Add(gridPosition);
				}
			}
		}
		return reachableSquares.ToArray();
	}

	public Vector2Int[] GetAttackableSquares(Vector2Int position, int Range) //TODO: Instead of checking opponent unit array and opponent tower, check all units and towers, then check if the teamcolor is diffrent
	{
		List<Vector2Int> attackableSquares = new List<Vector2Int>();
		List<Vector2Int> reachableSquares = new List<Vector2Int>();

		for (int x = 0; x <= BoardSize.X; x++)
		{
			for (int y = 0; y <= BoardSize.Y; y++)
			{
				Vector2Int gridPosition = new Vector2Int(x, y);
				if (gridPosition != position && Vector2Int.Distance(position, gridPosition) <= Range)
				{
					reachableSquares.Add(gridPosition);
				}
			}
		}

		Unit[] opponentUnits = _boardState.OpponentUnits;
		Vector2Int opponentTower = _boardState.OpponentTower.Position;

		for (int i = 0; i < reachableSquares.Count; i++)
		{
			Vector2Int gridPosition = reachableSquares[i];
			if (gridPosition.Equals(opponentTower))
			{
				attackableSquares.Add(gridPosition);
			}
			for (int j = 0; j < 1/*opponentUnits.Length*/; j++)
			{
				Vector2Int opponentUnit = opponentUnits[j].Position;
				if (gridPosition.Equals(opponentUnit))
				{
					attackableSquares.Add(gridPosition);
				}
			}
		}
		return attackableSquares.ToArray();
	}

	public bool IsSquareOccupied(Vector2Int position)
	{
		return IsSquareOccupiedByUnit(position) || IsSquareOccupiedByTower(position);
	}

	public bool IsSquareOccupiedByUnit(Vector2Int position)
	{
		return IsSquareOccupiedByMyUnit(position) || IsSquareOccupiedByOpponentUnit(position);
	}

	public bool IsSquareOccupiedByOpponentUnit(Vector2Int position)
	{
		Unit[] opponentUnits = _boardState.OpponentUnits;

		for (int i = 0; i < 1/*opponentUnits.Length*/; i++)
		{
			if (opponentUnits[i].Position.Equals(position))
			{
				return true;
			}
		}

		return false;
	}

	public bool IsSquareOccupiedByMyUnit(Vector2Int position)
	{
		Unit[] myUnits = _boardState.MyUnits;

		for (int i = 0; i < 1/*myUnits.Length*/; i++)
		{
			if (myUnits[i].Position.Equals(position))
			{
				return true;
			}
		}

		return false;
	}



	public bool IsSquareOccupiedByTower(Vector2Int position)
	{
		Tower myTower = _boardState.MyTower;
		Tower opponentTower = _boardState.OpponentTower;

		if (myTower.Position.Equals(position) || opponentTower.Position.Equals(position))
		{
			return true;
		}

		return false;
	}

	//TODO: ADD functions to change the Board state

}
