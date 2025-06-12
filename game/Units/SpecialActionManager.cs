using System;
using Blok3Game.Engine;
using Blok3Game.Engine.JSON;
using Blok3Game.GameStates;
using Blok3Game.Units;
using System.Collections.Generic;
using Blok3Game.Engine.SocketIOClient;

namespace Blok3Game.Units;

public class SpecialActionManager
{
	public static SpecialActionManager instance = new SpecialActionManager();
	public Dictionary<UnitTypes, SpecialAction> SpecialActions;

	SpecialActionManager()
	{
		SpecialActions = new Dictionary<UnitTypes, SpecialAction>
		{
			{ UnitTypes.Kamikaze, new SpecialAction(KamikazeAbility, (SpecialActionInput input) => TargetsAreValid(input, 1, 1, true, false, false, false, false, false, false, false)) },
			{ UnitTypes.FireFoot, new SpecialAction(null, (SpecialActionInput input) => TargetsAreValid(input)) },
			{ UnitTypes.Assasin, new SpecialAction(null, (SpecialActionInput input) => TargetsAreValid(input)) },
			{ UnitTypes.Teleporter, new SpecialAction(null, (SpecialActionInput input) => TargetsAreValid(input)) },
			{ UnitTypes.Golem, new SpecialAction(GolemAbility, (SpecialActionInput input) => TargetsAreValid(input, 1, 1, true, false, false, false, false, false, false, false)) },
			{ UnitTypes.Yeti, new SpecialAction(YetiAbility, (SpecialActionInput input) => TargetsAreValid(input, 1, 1, true, false, false, false, false, false, false, false)) },
			{ UnitTypes.KnightGuy, new SpecialAction(KnightAbility, (SpecialActionInput input) => TargetsAreValid(input, 1, 1, false, false, false, true, false, false, false, false)) },
			{ UnitTypes.TileInterupter, new SpecialAction(null, (SpecialActionInput input) => TargetsAreValid(input)) },
			{ UnitTypes.Wizard, new SpecialAction(WizardAbility, (SpecialActionInput input) => TargetsAreValid(input, 1, 1, false, false, false, false, false, true, false, false)) },
			{ UnitTypes.WizardSummon, null },
			{ UnitTypes.GreekGod, new SpecialAction(GreekGodAbility, (SpecialActionInput input) => TargetsAreValid(input, 1, 1, true, false, false, false, false, false, false, false)) },
			{ UnitTypes.Reviver, new SpecialAction(ReviverAbility, (SpecialActionInput input) => TargetsAreValid(input, 1, 1, false, false, true, false, false, false, false, false )) }
		};
	}




	//* helper functions for special actions

	public static Vector2Int[] GetPositionsInRadius(Vector2Int center, int radius, int boardSizeX = 8, int boardSizeY = 8)
	{
		List<Vector2Int> positions = new List<Vector2Int>();
		for (int x = -radius; x <= radius; x++)
		{
			for (int y = -radius; y <= radius; y++)
			{
				int newX = center.X + x;
				int newY = center.Y + y;
				if (newX >= 0 && newX < boardSizeX && newY >= 0 && newY < boardSizeY) //Checks if the position is within the board bounds
				{
					positions.Add(new Vector2Int(newX, newY));
				}
			}
		}
		return positions.ToArray();
	}

	public static Vector2Int[] GetPositionsInManhattanRadius(Vector2Int center, int radius, int boardSizeX = 8, int boardSizeY = 8)
	{
		List<Vector2Int> positions = new List<Vector2Int>();
		for (int x = -radius; x <= radius; x++)
		{
			for (int y = -radius; y <= radius; y++)
			{
				if (Math.Abs(x) + Math.Abs(y) <= radius) //Checks if the position is within the Manhattan distance
				{
					int newX = center.X + x;
					int newY = center.Y + y;
					if (newX >= 0 && newX < boardSizeX && newY >= 0 && newY < boardSizeY) //Checks if the position is within the board bounds
					{
						positions.Add(new Vector2Int(newX, newY));
					}
				}
			}
		}
		return positions.ToArray();
	}

	public static Vector2Int[] GetPositionsInHorizontalLine(Vector2Int target, int boardSizeX = 8)
	{
		List<Vector2Int> positions = new List<Vector2Int>();
		for (int x = 0; x < boardSizeX; x++)
		{
			positions.Add(new Vector2Int(x, target.Y)); //Adds all positions in the horizontal line
		}
		return positions.ToArray();
	}

	public static Vector2Int[] GetPositionsInVerticalLine(Vector2Int target, int boardSizeY = 8)
	{
		List<Vector2Int> positions = new List<Vector2Int>();
		for (int y = 0; y < boardSizeY; y++)
		{
			positions.Add(new Vector2Int(target.X, y)); //Adds all positions in the vertical line
		}
		return positions.ToArray();
	}

	public static bool TargetsAreValid(SpecialActionInput input, int minTargets = 1, int maxTargets = 1, bool canTargetSelf = true, bool canTargetAliveAllies = true, bool canTargetDeadAllies = true, bool canTargetAliveEnemies = true, bool canTargetDeadEnemies = true, bool canTargetEmptyTiles = true, bool canTargetMyTower = true, bool canTargetEnemyTower = true)
	{
		if (input.Targets.Length < minTargets || input.Targets.Length > maxTargets)
		{
			Console.Write("wrong target amount");
			return false; //Checks if the amount of targets is within the range
		}
		Unit abilityUser = input.BoardState.Units[input.AbilityUserID];

		if (abilityUser.Position.Distance(input.Targets[0]) > abilityUser.UnitType.SpecialMoveRange)
		{
			return false;
		}

		if (!canTargetSelf && input.Targets[0].Equals(abilityUser.Position))
			{
				Console.Write("you should not target self");
				return false; //Checks if the ability user is targeting itself
			}

		if (canTargetSelf && input.Targets[0].Equals(abilityUser.Position))
		{
			Console.Write("you should target self");
			return true; //Checks if the ability user is targeting itself
		}

		TeamColor userTeamColor = abilityUser.TeamColor;

		for (int i = 0; i < input.Targets.Length; i++)
		{
			Unit targetUnit = input.BoardState.GetUnitFromPosition(input.Targets[i]);
			Tower targetTower = input.BoardState.GetTowerFromPosition(input.Targets[i]);
			if (targetUnit == null && targetTower == null)
			{
				if (!canTargetEmptyTiles) { Console.Write("SMTH SMTH TILES"); return false; }
				continue;
			}

			if (targetUnit != null)
			{
				Console.Write("UNIT IS NOT NULL");
				if (!canTargetAliveAllies  && targetUnit.TeamColor == userTeamColor && targetUnit.IsAlive) return false;
				if (!canTargetDeadAllies && targetUnit.TeamColor == userTeamColor && !targetUnit.IsAlive) return false;
				if (!canTargetAliveEnemies && targetUnit.TeamColor != userTeamColor && targetUnit.IsAlive) return false;
				if (!canTargetDeadEnemies && targetUnit.TeamColor != userTeamColor && !targetUnit.IsAlive) return false;
			}

			if (targetTower != null)
			{
				Console.Write("wtowershitt");
				if (!canTargetMyTower && targetTower.TeamColor == userTeamColor) return false;
				if (!canTargetEnemyTower && targetTower.TeamColor != userTeamColor) return false;
			}
		}
		Console.Write("IT SHOULD WORK");
		return true;
	}

	private static Unit CreateSkeleton(Unit summoner, Vector2Int pos)
	{
		Unit skeleton = new Unit(UnitManager.instance.WizardSummon, pos); //this var is to make code more clear (skeleton is better than newTurnOrder[j] repeating)
		skeleton.TeamColor = summoner.TeamColor;
		skeleton.StatusEffectsAmount++;
		skeleton.CurrentStatusEffects[skeleton.StatusEffectsAmount] = new StatusEffect(4, 2); //This will kill the skeleton in 2 turns when the status gets removed
		return skeleton;
	}

	private static Unit[] AddUnitToArray(Unit[] oldArray, Unit unitToAdd)
	{
		Unit[] newArray = new Unit[oldArray.Length + 1]; //makes new array with 1 extra space
		for (int i = 0; i < oldArray.Length; i++)
		{
			newArray[i] = oldArray[i]; //Transfers the units to the new array
		}
		newArray[oldArray.Length] = unitToAdd; //adds the unitToAdd in the last slot
		return newArray;
	}

	//* special actions
	/*
	public static bool NAME(SpecialActionInput input)
	{

	}
	*/

	public static void KamikazeAbility(SpecialActionInput input)
	{
		const int unitDamage = 10;
		const int towerDamage = 15;
		Unit self = input.BoardState.Units[input.AbilityUserID];
		self.ApplyDamage(self.CurrentHealth);
		Vector2Int[] targets = GetPositionsInRadius(self.Position, 1); //Gets all tiles in a 3x3 area around the unit
		foreach (Vector2Int targetPos in targets)
		{
			Unit target = input.BoardState.GetUnitFromPosition(targetPos);
			if (target != null && target.IsAlive)
			{
				target.ApplyDamage(unitDamage);
			}

			Tower tower = input.BoardState.GetTowerFromPosition(targetPos);
			if (tower != null && tower.IsAlive)
			{
				tower.ApplyDamage(towerDamage);
			}
		}
	}


	public static void ReviverAbility(SpecialActionInput input)
	{
		Unit target = input.BoardState.GetUnitFromPosition(input.Targets[0]);
		if (target == null || target.IsAlive) return; //Checks if the target is a valid unit and is dead
		target.CurrentHealth = target.UnitType.MaxHealth / 2;
		target.IsAlive = true;
	}

	public static void KnightAbility(SpecialActionInput input)
	{
		Unit self = input.BoardState.Units[input.AbilityUserID];
		Unit target = input.BoardState.GetUnitFromPosition(input.Targets[0]);
		if (target == null || !target.IsAlive || target.TeamColor == self.TeamColor) return; //Checks if the target is a valid unit and is alive and is an enemy
		target.StatusEffectsAmount++;
		target.CurrentStatusEffects[target.StatusEffectsAmount] = new StatusEffect(1, 2); //needs refrence
		target.CurrentStatusEffects[target.StatusEffectsAmount].ApplyEffect(target);
	}

	public static void GreekGodAbility(SpecialActionInput input)
	{
		Unit self = input.BoardState.Units[input.AbilityUserID];
		Vector2Int[] targets = GetPositionsInRadius(self.Position, 1);
		foreach (Vector2Int targetPos in targets)
		{
			Unit target = input.BoardState.GetUnitFromPosition(targetPos);
			if (target != null && target.IsAlive && target.TeamColor == self.TeamColor)
			{
				target.CurrentHealth += 10;
			}
		}
	}

	public static void YetiAbility(SpecialActionInput input)
	{
		Unit self = input.BoardState.Units[input.AbilityUserID];
		Vector2Int[] targets = GetPositionsInRadius(self.Position, 1);
		foreach (Vector2Int targetPos in targets)
		{
			Unit target = input.BoardState.GetUnitFromPosition(targetPos);
			if (target != null && target.IsAlive && target.TeamColor != self.TeamColor)
			{
				target.StatusEffectsAmount++;
				target.CurrentStatusEffects[target.StatusEffectsAmount] = new StatusEffect(3, 2);
				target.CurrentStatusEffects[target.StatusEffectsAmount].ApplyEffect(target);
			}
		}
	}

	public static void GolemAbility(SpecialActionInput input)
	{
		Unit self = input.BoardState.Units[input.AbilityUserID];
		self.StatusEffectsAmount++;
		self.CurrentStatusEffects[self.StatusEffectsAmount] = new StatusEffect(2, 1);
		self.CurrentStatusEffects[self.StatusEffectsAmount].ApplyEffect(self);
	}

	public static void WizardAbility(SpecialActionInput input)
	{
		Unit self = input.BoardState.Units[input.AbilityUserID];
		Unit skeleton = CreateSkeleton(self, input.Targets[0]); //Creates a skeleton with a status effect that kills it in 2 turns
		Unit[] newTurnOrder = AddUnitToArray(input.BoardState.Units, skeleton);  //Creates a new array with the skeleton
		input.BoardState.Units = newTurnOrder;
	}

	// private static Vector2Int[] GetTilesForFlameFootTarget(Unit self, Vector2Int mousePos)
	// {   //returns array of tiles, each tile will gain an effect except the last one(the tile clicked with mouse) in array which is where the unit will move to
	// 	//older version of this function's code is commented below this function
	// 	//the flameFoot can not go diagonal, an earlier preformed check will make sure either dy or dx is 0, (if one of those is 0, it means the line is not diagonal)
	// 	int dy = mousePos.Y - self.Position.Y; //Vertical distance
	// 	int dx = mousePos.X - self.Position.X; //Horizontal distance
	// 	int multiplier = 0;

	// 	if (dx != 0) //Travels Horizontal
	// 	{
	// 		int arrayLengthX = 1 + Math.Abs(dx);
	// 		int TileArray = new Vector2Int[arrayLengthX];
	// 		if (dx < 0) //going left
	// 		{
	// 			multiplier = -1;
	// 		}
	// 		else //going right
	// 		{
	// 			multiplier = 1;
	// 		}

	// 		for (int i = 0; i < arrayLengthX; i++)
	// 		{
	// 			TileArray[i] = new Vector2Int(self.Position.X + (i * multiplier), self.Position.Y);
	// 		}
	// 		return TileArray;
	// 	}

	// 	if (dy != 0)
	// 	{
	// 		//Travels vertical
	// 		var arrayLengthY = 1 + Math.Abs(dy);
	// 		var TileArray = new Vector2Int[arrayLengthY];
	// 		if (dy < 0) //going up
	// 		{
	// 			multiplier = -1;
	// 		}
	// 		else //going down
	// 		{
	// 			multiplier = 1;
	// 		}

	// 		for (int i = 0; i < arrayLengthY; i++)
	// 		{
	// 			TileArray[i] = new Vector2Int(self.Position.X + (i * multiplier), self.Position.Y);
	// 		}
	// 		return TileArray;
	// 	}
	// 	return null;
	// }

	// private static Vector2Int[] GetTilesForAssasinTarget(Unit self, Vector2Int mousePos) //For the diagonal tiles it attacks
	// {
	// 	var xDistance = Math.Abs(self.Position.X - mousePos.X);
	// 	var yDistance = Math.Abs(self.Position.Y - mousePos.Y);
	// 	if (xDistance == yDistance && xDistance <= self.UnitType.SpecialMoveRange && xDistance >= 0)
	// 	{
	// 		var TileArray = new Vector2Int[3];
	// 		if (self.Position.X < mousePos.X && self.Position.Y < mousePos.Y) //tiles are rightBelow
	// 		{
	// 			for (int i = 0; i < 3; i++)
	// 			{
	// 				var xy = i + 1;
	// 				TileArray[i] = new Vector2Int(self.Position.X + i, self.Position.Y + i);
	// 			}
	// 			return TileArray;
	// 		}

	// 		if (self.Position.X < mousePos.X && self.Position.Y > mousePos.Y) //tiles are rightTop
	// 		{
	// 			for (int i = 0; i < 3; i++)
	// 			{
	// 				var xy = i + 1;
	// 				TileArray[i] = new Vector2Int(self.Position.X + i, self.Position.Y - i);
	// 			}
	// 		}

	// 		if (self.Position.X > mousePos.X && self.Position.Y < mousePos.Y) //tiles are LeftBelow
	// 		{
	// 			for (int i = 0; i < 3; i++)
	// 			{
	// 				var xy = i + 1;
	// 				TileArray[i] = new Vector2Int(self.Position.X - i, self.Position.Y + i);
	// 			}
	// 		}
	// 		if (self.Position.X > mousePos.X && self.Position.Y > mousePos.Y) //tiles are LeftTop
	// 		{
	// 			for (int i = 0; i < 3; i++)
	// 			{
	// 				var xy = i + 1;
	// 				TileArray[i] = new Vector2Int(self.Position.X - i, self.Position.Y - i);
	// 			}
	// 		}
	// 	}
	// 	return null;
	// }

	// private static bool CheckIfTargetIsValidGAssasin(Unit target, Unit self, Vector2Int mousePos)
	// {
	// 	var TileArray = GetTilesForAssasinTarget(self, mousePos);
	// 	if (TileArray != null)
	// 	{
	// 		for (int i = 0; i < TileArray.Length; i++) //Checks to see if the target is on the tileSet
	// 		{
	// 			if (TileArray[i] == target.Position && target.IsAlive && target.TeamColor != self.TeamColor)
	// 			{

	// 			}
	// 		}
	// 	}
	// 	return false;
	// }

	// private static bool CheckIfTargetIsValidGAssasin(Tower target, Unit self, Vector2Int mousePos)
	// {
	// 	var TileArray = GetTilesForAssasinTarget(self, mousePos);
	// 	if (TileArray != null)
	// 	{
	// 		for (int i = 0; i < TileArray.Length; i++) //Checks to see if the target is on the tileSet
	// 		{
	// 			if (TileArray[i] == target.Position && target.IsAlive && target.TeamColor != self.TeamColor)
	// 			{

	// 			}
	// 		}
	// 	}
	// 	return false;
	// }

	// public static bool AssasinAbility(Unit self, Vector2Int mousePos) //only checks the 3 tiles from the group
	// { //Does not have a doublecheck
	// 	var tiles = GetTilesForAssasinTarget(self, mousePos);
	// 	for (int j = 0; j < tiles.Length; j++)
	// 	{
	// 		for (int l = 0; l < AllTowers.Length; l++)
	// 		{
	// 			if (tiles[j].Equals(AllTowers[l].Position) && AllTowers[l].IsAlive && AllTowers[l].TeamColor != self.TeamColor)
	// 			{
	// 				HandleAbilityDamage(AllTowers[l], 10);
	// 			}
	// 		}

	// 		for (int i = 0; i < AllUnits.Length; i++)
	// 		{
	// 			if (tiles[j].Equals(AllUnits[i].Position) && AllUnits[i].IsAlive && AllUnits[i].TeamColor != self.TeamColor)
	// 			{
	// 				HandleAbilityDamage(AllUnits[i], 10);
	// 			}
	// 		}
	// 	}
	// }

	// private static TileEffect[] FlameFootAbility(Unit self, Vector2Int mousePos)
	// {
	// 	if (CheckIfTargetIsValidEmptyTile(self, mousePos)) //This is a double check, since the check is also preformed before sending packet
	// 	{
	// 		var tiles = GetTilesForFlameFootTarget(self, mousePos);
	// 		var effectedTiles = new TileEffect[tiles.Length - 1]; //excludes the last tile in the array where flameFoot will move to
	// 		for (int i = 0; i < tiles.Length - 1; i++)
	// 		{
	// 			effectedTiles[i] = new TileEffect(1, 3, tiles[i]);
	// 		}
	// 		self.Position = tiles[tiles.Length - 1]; //moves to the last tile in the array
	// 		return effectedTiles;
	// 	}
	// 	return null;
	// }

	// private static Vector2Int[] GetTilesAssasinClick(Unit self) //for tileOverlay
	// {
	// 	List<Vector2Int> reachableSquares = new List<Vector2Int>();

	// 	var positionForCheckTopRight = new Vector2Int(self.Position.X + 1, self.Position.Y - 1);
	// 	var positionForCheckTopLeft = new Vector2Int(self.Position.X - 1, self.Position.Y - 1);
	// 	var positionForCheckBottomRight = new Vector2Int(self.Position.X + 1, self.Position.Y + 1);
	// 	var positionForCheckBottomLeft = new Vector2Int(self.Position.X - 1, self.Position.Y + 1);

	// 	var tileSetTopRight = GetTilesForAssasinTarget(self, positionForCheckTopRight);
	// 	var tileSetTopLeft = GetTilesForAssasinTarget(self, positionForCheckTopLeft);
	// 	var tileSetBottomRight = GetTilesForAssasinTarget(self, positionForCheckBottomRight);
	// 	var tileSetBottomLeft = GetTilesForAssasinTarget(self, positionForCheckBottomLeft);

	// 	for (int i = 0; i < tileSetTopRight.Length; i++) //All have the same length, i only picked topright because i had to pick any 1 of them
	// 	{
	// 		reachableSquares.Add(tileSetTopRight[i]);
	// 		reachableSquares.Add(tileSetTopLeft[i]);
	// 		reachableSquares.Add(tileSetBottomRight[i]);
	// 		reachableSquares.Add(tileSetBottomLeft[i]);
	// 	}
	// 	return reachableSquares.ToArray(); //This returns all tiles in the 3 space diagonal shape, even when it can not be targeted
	// 									   //The reason for this is that to check all 4 tilesets for all enemy units would need to many for loops and that might cause lag
	// }

	// private static Vector2Int[] GetTilesForFlameFootClick(Unit self) //for tileOverlay
	// {
	// 	List<Vector2Int> reachableSquares = new List<Vector2Int>();

	// 	var positionForCheckTop = new Vector2Int(self.Position.X, self.Position.Y - 2);
	// 	var positionForCheckLeft = new Vector2Int(self.Position.X - 2, self.Position.Y);
	// 	var positionForCheckRight = new Vector2Int(self.Position.X + 2, self.Position.Y);
	// 	var positionForCheckBottom = new Vector2Int(self.Position.X, self.Position.Y - 2);

	// 	var tileSetTop = GetTilesForFlameFootTarget(self, positionForCheckTop);
	// 	var tileSetLeft = GetTilesForFlameFootTarget(self, positionForCheckLeft);
	// 	var tileSetRight = GetTilesForFlameFootTarget(self, positionForCheckRight);
	// 	var tileSetBottom = GetTilesForFlameFootTarget(self, positionForCheckBottom);

	// 	for (int i = 1; i < tileSetTop.Length; i++) //All have the same length, i only picked topright because i had to pick any 1 of them
	// 	{ //Starts at 1 because we dont want the tile currently occupied by the user, only the tiles it can move to
	// 		if (CheckIfTargetIsValidFlameFoot(self, tileSetTop[i]))
	// 		{
	// 			reachableSquares.Add(tileSetTop[i]);
	// 		}
	// 		if (CheckIfTargetIsValidFlameFoot(self, tileSetLeft[i]))
	// 		{
	// 			reachableSquares.Add(tileSetLeft[i]); ;
	// 		}
	// 		if (CheckIfTargetIsValidFlameFoot(self, tileSetRight[i]))
	// 		{
	// 			reachableSquares.Add(tileSetRight[i]);
	// 		}
	// 		if (CheckIfTargetIsValidFlameFoot(self, tileSetBottom[i]))
	// 		{
	// 			reachableSquares.Add(tileSetBottom[i]);
	// 		}
	// 	}
	// 	return reachableSquares.ToArray();
	// }

	public static void CreatePacket(bool isBeginningPlayer, int abilityUserID, Vector2Int target)
	{
		SocketClient.Instance.SendDataPacket(new SpecialAbilityPacket()
		{
			GameData = new GameData()
			{
				RoomId = SocketClient.Instance.RoomId,
				IsBeginningPlayer = isBeginningPlayer
			},
			AbilityUserID = abilityUserID,
			Targets = new Vector2Int[] { target },
		});
	}
}
