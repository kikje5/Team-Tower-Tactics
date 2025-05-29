using System;
using System.Collections.Generic;
using System.Linq;
using Blok3Game.Engine;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.JSON;
using Blok3Game.Engine.SocketIOClient;
using Blok3Game.GameStates;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Blok3Game.Units;

public class UnitManager
{
    public List<UnitType> UnitsList = new List<UnitType>();
    public UnitType Kamikaze;
    public UnitType FireFoot;
    public UnitType Assasin;
    public UnitType Teleporter;
    public UnitType Golem;
    public UnitType Yeti;
    public UnitType KnightGuy;
    public UnitType TileInterupter;
    public UnitType Wizard;
    public UnitType WizardSummon;
    public UnitType GreekGod;
    public UnitType Reviver;
    public Unit[] AllUnits;
    public Unit[] BeginningPlayerUnits;
    public Unit[] SecondPlayerUnits;
    public Tower[] AllTowers;
    public TileEffect[] tileEffects;
    public GameState gameState;

    //public Dictionary<string, Action<GameObjectList>> SpecialKamikaze;
    public event Action<GameObjectList> SpecialKamikaze;

    public UnitManager()
    {
        //name, sprite, core, damage, health, defence, initiative, movement, attackrange, specialrange, special
        Kamikaze = new UnitType("kamikaze", "Images/Units/BlueKamikaze", UnitCoreClass.Attack, 15, 5, 0, 20, 3, 1, 1, SpecialKamikaze, 0);
        FireFoot = new UnitType("FireFoot", null, UnitCoreClass.Attack, 15, 8, 0, 17, 3, 1, 3, null, 5);
        Assasin = new UnitType("Assasin", null, UnitCoreClass.Attack, 15, 6, 0, 18, 3, 1, 3, null, 6);
        Teleporter = new UnitType("Teleporter", null, UnitCoreClass.Attack, 10, 8, 0, 19, 4, 1, 1, null, 0);

        Golem = new UnitType("Golem", null, UnitCoreClass.Defence, 5, 20, 5, 8, 1, 1, 1, null, 3);
        Yeti = new UnitType("Yeti", null, UnitCoreClass.Defence, 5, 20, 5, 6, 1, 1, 2, null, 3);
        KnightGuy = new UnitType("KnightGuy", "Images/Units/RedKnight", UnitCoreClass.Defence, 10, 20, 5, 5, 2, 1, 1, null, 1);

        TileInterupter = new UnitType("TileInterupter", null, UnitCoreClass.Support, 5, 13, 2, 13, 2, 1, 1, null, 0);
        Wizard = new UnitType("Wizard", null, UnitCoreClass.Support, 5, 12, 2, 12, 1, 1, 1, null, 4);
        GreekGod = new UnitType("GreekGod", null, UnitCoreClass.Support, 5, 12, 2, 11, 2, 1, 2, null, 3);
        Reviver = new UnitType("Reviver", null, UnitCoreClass.Support, 5, 10, 3, 7, 2, 1, 20, null, 2);

        WizardSummon = new UnitType("Skeleton", null, UnitCoreClass.Support, 5, 5, 0, 0, 2, 1, 0, null, 0);
        //All units currently only have an attack range of 1
        //Sprites are null for now
        //special ability range is 1 and the ability is null for now
        //for the cases (old)
        // 0 = placeholder
        //1 = checkEnemy
        //2 = checkAlly
        //3 = checkSelf
        //4 = checkTile
        //5 = firefoot
        //6 = assasin
        //5 and 6 are special

        UnitsList.Add(Kamikaze);
        UnitsList.Add(FireFoot);
        UnitsList.Add(Assasin);
        UnitsList.Add(Teleporter);

        UnitsList.Add(Golem);
        UnitsList.Add(Yeti);
        UnitsList.Add(KnightGuy);

        UnitsList.Add(TileInterupter);
        UnitsList.Add(Wizard);
        UnitsList.Add(GreekGod);
    }

    private Unit GetTargetFromPacketUnit(SpecialAbilityPacket SpecialData) //when recieving data, uses the pos data to identify target
    {
        var TargetPosition = new Vector2(SpecialData.X, SpecialData.Y);
        for (var i = 0; i < AllUnits.Length; i++) //Checks for a target(unit)
        {
            if (TargetPosition.Equals(AllUnits[i].Position)) //If the unit is the target
            {
                return AllUnits[i];
            }
        }
        return null;
    }

    private Tower GetTargetFromPacketTower(SpecialAbilityPacket SpecialData) //when recieving data, uses the pos data to identify target
    {
        var TargetPosition = new Vector2(SpecialData.X, SpecialData.Y);
        for (var i = 0; i < AllTowers.Length; i++) //Checks for a target(tower)
        {
            if (TargetPosition.Equals(AllTowers[i].Position)) //If the tower is the target
            {
                return AllTowers[i];
            }
        }
        return null;
    }

    /*
    private bool PreformAbilitySendPacketUnit(Vector2Int mousePos, Unit self) //This is an older function
    {
        var target = CheckMouseCollisionUnits(mousePos); //sets the target
        if (target == null && (self.UnitType.CheckCase != 4 || self.UnitType.CheckCase != 5)) //If the mouse did not click a unit except case 4 and 5
        {
            return false;
        }

        switch (self.UnitType.CheckCase)
        {
            case 0: //Targets Enemy unit or tower
                if (CheckIfTargetIsValidEnemy(self, target)) //Check if target is valid
                {
                    CreatePacket(false, 1, mousePos); //false and 1 are placeholders
                    return true;
                }
                break;
            case 1: //Targets Enemy unit or tower
                if (CheckIfTargetIsValidEnemy(self, target)) //Check if target is valid
                {
                    CreatePacket(false, 1, mousePos); //false and 1 are placeholders
                    return true;
                }
                break;
            case 2: //Targets Teammate
                if (CheckIfTargetIsValidDeadTeammate(self, target)) //Check if target is valid
                {
                    CreatePacket(false, 1, mousePos); //false and 1 are placeholders
                    return true;
                }
                break;
            case 3: //Targets Self or area around self
                if (CheckIfTargetIsValidSelf(self, target)) //Check if target is valid
                {
                    CreatePacket(false, 1, mousePos); //false and 1 are placeholders
                    return true;
                }
                break;
            case 4: //Targets gridTile
                if (CheckIfTargetIsValidEmptyTile(self, mousePos)) //Check if target is valid
                {
                    CreatePacket(false, 1, mousePos); //false and 1 are placeholders
                    return true;
                }
                break;
            case 5: //Targets empty gridTile (flamefoot)
                if (CheckIfTargetIsValidFlameFoot(self, mousePos)) //Check if target is valid
                {
                    CreatePacket(false, 1, mousePos); //false and 1 are placeholders
                    return true;
                }
                break;
            case 6: //Targets occupied grid (assasin)
                if (CheckIfTargetIsValidGAssasin(target, self, mousePos)) //Check if target is valid
                {
                    CreatePacket(false, 1, mousePos); //false and 1 are placeholders
                    return true;
                }
                break;
        }
        return false;
    }

    private bool PreformAbilitySendPacketTower(Vector2Int mousePos, Unit self)
    {
        var target = CheckMouseCollisionTowers(mousePos); //sets the target
        if (target == null) //if the mouse did not click a tower
        {
            return false;
        }

        switch (self.UnitType.CheckCase)
        {
            case 0: //Targets Enemy unit or tower
                if (CheckIfTargetIsValidEnemy(self, target)) //Check if target is valid
                {
                    CreatePacket(false, 1, mousePos); //false and 1 are placeholders
                    return true;
                }
                break;
            case 6: //Targets occupied grid (assasin)
                if (CheckIfTargetIsValidGAssasin(target, self, mousePos)) //Check if target is valid
                {
                    CreatePacket(false, 1, mousePos); //false and 1 are placeholders
                    return true;
                }
                break;
        }
        return false;
    }
    */

    /*
    public void HandleAbilityData(AttackPacket attackData) //when packet is recieved, will preform ability (old function)
    {
        //TODO: Identify and use the correct ability (using attackData to check the unit preforming the ability)
        var targetUnit = GetTargetFromPacketUnit(attackData);
        var targetTower = GetTargetFromPacketTower(attackData);
        var targetTile = new Vector2Int(attackData.X, attackData.Y);
        //KamikazeAbility(allUnits[attackData.AttackingUnitId], target); example code
    }

*/
    private void KamikazeAbility(Unit self, Unit target)
    {
        if (CheckIfTargetIsValidEnemy(self, target)) //This is a double check, since the check is also preformed before sending packet
        {
            HandleAbilityDamage(self, 99999);
            HandleAbilityDamage(target, 99999);
        }
    }


    private void KamikazeAbility(Unit self, Tower target)
    {
        if (CheckIfTargetIsValidEnemy(self, target)) //This is a double check, since the check is also preformed before sending packet
        {
            HandleAbilityDamage(self, 99999);
            HandleAbilityDamage(target, 10);
        }
    }

    private void ReviverAbility(Unit self, Unit target)
    {
        if (CheckIfTargetIsValidDeadTeammate(self, target)) //This is a double check, since the check is also preformed before sending packet
        {
            target.CurrentHealth = target.UnitType.MaxHealth;
            target.IsAlive = true;
        }
    }

    private void KnightAbility(Unit self, Unit target)
    {
        if (CheckIfTargetIsValidEnemy(self, target)) //This is a double check, since the check is also preformed before sending packet
        {
            target.StatusEffectsAmount++;
            target.CurrentStatusEffects[target.StatusEffectsAmount] = new StatusEffect(1, 2);
            target.CurrentStatusEffects[target.StatusEffectsAmount].ApplyEffect(target);
        }
    }

    private void GreekGodAbility(Unit self, Unit target) //target is just for double check
    {
        if (CheckIfTargetIsValid3x3Ally(self, target)) //This is a double check, since the check is also preformed before sending packet
        {
            var tiles = GetTilesAroundSelf3x3(self);
            for (var i = 0; i < AllUnits.Length; i++) //It effects all ally units in their area including itself
            {
                for (var j = 0; j < tiles.Length; j++)
                {
                    if (tiles[j].Equals(AllUnits[i].Position) && AllUnits[i].IsAlive && AllUnits[i].TeamColor == self.TeamColor)
                    {
                        AllUnits[i].CurrentHealth += 10;
                    }
                }
            }
        }
    }

    private void YetiAbility(Unit self, Unit target) //target is just for double check
    {
        if (CheckIfTargetIsValid3x3Enemy(self, target))
        {
            var tiles = GetTilesAroundSelf3x3(self);
            for (var i = 0; i < AllUnits.Length; i++) //It effects all enemy units in their area
            {
                for (var j = 0; j < tiles.Length; j++)
                {
                    if (tiles[j].Equals(AllUnits[i].Position) && AllUnits[i].IsAlive && AllUnits[i].TeamColor != self.TeamColor) //3x3 area
                    {
                        AllUnits[i].StatusEffectsAmount++;
                        AllUnits[i].CurrentStatusEffects[AllUnits[i].StatusEffectsAmount] = new StatusEffect(3, 2);
                        AllUnits[i].CurrentStatusEffects[AllUnits[i].StatusEffectsAmount].ApplyEffect(AllUnits[i]);
                    }
                }
            }
        }
    }

    private void GolemAbility(Unit self)
    {
        //Does not have a doublecheck, dont think it needs one since it targets self and the check would just preform if(self == self)
        self.StatusEffectsAmount++;
        self.CurrentStatusEffects[self.StatusEffectsAmount] = new StatusEffect(2, 1);
        self.CurrentStatusEffects[self.StatusEffectsAmount].ApplyEffect(self);
    }

    private void WizardAbility(Unit self, Vector2Int mousePos)
    {
        if (CheckIfTargetIsValidEmptyTile(self, mousePos)) //This is a double check, since the check is also preformed before sending packet
        {
            var skeleton = CreateSkeleton(self, mousePos); //Creates a skeleton with a status effect that kills it in 2 turns
            var newTurnOrder = AddUnitToArray(AllUnits, skeleton);  //Creates a new array with the skeleton
            AllUnits = newTurnOrder; //Updates the AllUnits array in UnitManager
            if (skeleton.TeamColor == TeamColor.Blue) //Beginning player is always blue
            {
                var newBeginningPlayerUnits = AddUnitToArray(BeginningPlayerUnits, skeleton); //Creates a new array with the skeleton
                BeginningPlayerUnits = newBeginningPlayerUnits; //Updates the BeginningPlayerUnits array in UnitManager
                return;
            }
            var newSecondPlayerUnits = AddUnitToArray(SecondPlayerUnits, skeleton); //Creates a new array with the skeleton
            SecondPlayerUnits = newSecondPlayerUnits; //Updates the SecondPlayerUnits array in UnitManager
        }
        //TODO: replace the old arrays in GameState with the new ones
    }

    private Unit CreateSkeleton(Unit summoner, Vector2Int pos)
    {
        var skeleton = new Unit(WizardSummon, pos); //this var is to make code more clear (skeleton is better than newTurnOrder[j] repeating)
        skeleton.TeamColor = summoner.TeamColor;
        skeleton.StatusEffectsAmount++;
        skeleton.CurrentStatusEffects[skeleton.StatusEffectsAmount] = new StatusEffect(4, 2); //This will kill the skeleton in 2 turns when the status gets removed
        return skeleton;
    }

    private Unit[] AddUnitToArray(Unit[] oldArray, Unit unitToAdd)
    {
        var newArray = new Unit[oldArray.Length + 1]; //makes new array with 1 extra space
        for (int i = 0; i < oldArray.Length; i++)
        {
            newArray[i] = oldArray[i]; //Transfers the units to the new array
        }
        newArray[oldArray.Length] = unitToAdd; //adds the unitToAdd in the last slot
        return newArray;
    }

    private TileEffect[] AddTilesToArray(TileEffect[] oldArray, TileEffect[] tilesToAdd)
    {
        var newArray = new TileEffect[oldArray.Length + tilesToAdd.Length]; //makes new array with extra space(s)
        for (int i = 0; i < oldArray.Length; i++)
        {
            newArray[i] = oldArray[i]; //Transfers the units to the new array
        }
        for (int j = 0; j < tilesToAdd.Length; j++)
        {
            newArray[oldArray.Length + j] = tilesToAdd[j]; //adds the unitToAdd in the last slot
        }
        return newArray;
    }
    //8 target types for confirming action
    //there will be a mouseGridPos = turnOrder[i] check before these functions are called

    //1 self. it will check if the clicked unit was the unit using the ability, then the ability function itself will effect itself
    //2 single unit target teammate. it will check if the clicked unit was an ally unit within range
    //3 single unit target enemy. it will check if the clicked unit was an enemy unit within range

    //4, 5 and 6 are unique, 4 and 5 wont have the mouseGridPos check before being called.
    //all these check for a grid
    //7 and checks all tiles in a 3x3 area, 7 for ally and 8 for enemy

    private Unit CheckMouseCollisionUnits(Vector2Int mousePos) //returns the unit that was clicked
    {
        for (int i = 0; i < AllUnits.Length; i++)
        {
            if (mousePos.Equals(AllUnits[i].Position))
            {
                return AllUnits[i];
            }
        }
        return null;
    }

    private Tower CheckMouseCollisionTowers(Vector2Int mousePos) //returns the tower that was clicked
    {
        for (int i = 0; i < AllTowers.Length; i++)
        {
            if (mousePos.Equals(AllTowers[i].Position))
            {
                return AllTowers[i];
            }
        }
        return null;
    }
    private bool CheckIfTargetIsValidSelf(Unit self, Unit target)
    {
        return (Vector2Int.Distance(self.Position, target.Position) <= 0);
    }

    private bool CheckIfTargetIsValidDeadTeammate(Unit self, Unit target) //for revive, only works on dead units
    {
        return (Vector2Int.Distance(self.Position, target.Position) > 0 && Vector2Int.Distance(self.Position, target.Position) <= self.UnitType.SpecialMoveRange && self.TeamColor == target.TeamColor && !target.IsAlive);
    }

    private bool CheckIfTargetIsValidEnemy(Unit self, Unit target)
    {
        return (Vector2Int.Distance(self.Position, target.Position) <= self.UnitType.SpecialMoveRange && !(self.TeamColor == target.TeamColor) && target.IsAlive);
    }

    private bool CheckIfTargetIsValidEnemy(Unit self, Tower target)
    {
        return (Vector2Int.Distance(self.Position, target.Position) <= self.UnitType.SpecialMoveRange && !(self.TeamColor == target.TeamColor) && target.IsAlive);
    }

    private bool CheckIfTargetIsValidEmptyTile(Unit self, Vector2Int mousePos)
    {
        return (Vector2Int.Distance(self.Position, mousePos) <= self.UnitType.SpecialMoveRange && CheckIfSpaceEmpty(mousePos));
    }

    private bool CheckIfTargetIsValidFlameFoot(Unit self, Vector2Int mousePos)
    {
        if (self.Position.Distance(mousePos) > self.UnitType.SpecialMoveRange)
        {
            return false;
        }

        var xDistance = Math.Abs(self.Position.X - mousePos.X);
        var yDistance = Math.Abs(self.Position.Y - mousePos.Y);
        if (xDistance != 0 && yDistance != 0) //if the line between ability using unit and target space is not horizontal or verticle
        {
            return false;
        }

        if (!CheckIfSpaceEmpty(mousePos)) //if space is occupied
        {
            return false;
        }

        return true;
    }

    private bool CheckIfTargetIsValid3x3Ally(Unit self, Unit target)
    {
        if (!(target.IsAlive && target.TeamColor == self.TeamColor))
        {
            return false;
        }

        var tiles = GetTilesAroundSelf3x3(self);
        foreach (Vector2Int tile in tiles)
        {
            if (target.Position.Equals(tile))
            {
                return true;
            }
        }
        return false;
    }

    private bool CheckIfTargetIsValid3x3Enemy(Unit self, Unit target)
    {
        if (!(target.IsAlive && target.TeamColor != self.TeamColor))
        {
            return false;
        }

        var tiles = GetTilesAroundSelf3x3(self);
        foreach (Vector2Int tile in tiles)
        {
            if (target.Position.Equals(tile))
            {
                return true;
            }
        }
        return false;
    }

    private Vector2Int[] GetTilesForFlameFootTarget(Unit self, Vector2Int mousePos)
    {   //returns array of tiles, each tile will gain an effect except the last one(the tile clicked with mouse) in array which is where the unit will move to
        //older version of this function's code is commented below this function
        //the flameFoot can not go diagonal, an earlier preformed check will make sure either dy or dx is 0, (if one of those is 0, it means the line is not diagonal)
        var dy = mousePos.Y - self.Position.Y; //Vertical distance
        var dx = mousePos.X - self.Position.X; //Horizontal distance
        var multiplier = 0;

        if (dx != 0) //Travels Horizontal
        {
            var arrayLengthX = 1 + Math.Abs(dx);
            var TileArray = new Vector2Int[arrayLengthX];
            if (dx < 0) //going left
            {
                multiplier = -1;
            }
            else //going right
            {
                multiplier = 1;
            }

            for (int i = 0; i < arrayLengthX; i++)
            {
                TileArray[i] = new Vector2Int(self.Position.X + (i * multiplier), self.Position.Y);
            }
            return TileArray;
        }

        if (dy != 0)
        {
            //Travels vertical
            var arrayLengthY = 1 + Math.Abs(dy);
            var TileArray = new Vector2Int[arrayLengthY];
            if (dy < 0) //going up
            {
                multiplier = -1;
            }
            else //going down
            {
                multiplier = 1;
            }

            for (int i = 0; i < arrayLengthY; i++)
            {
                TileArray[i] = new Vector2Int(self.Position.X + (i * multiplier), self.Position.Y);
            }
            return TileArray;
        }
        return null;
    }

        /* Old method of this function
        //&& self.Position.Y == mousePos.Y is not needed, a diffrent check already makes sure the line is not diagonal
        if (self.Position.X + 2 == mousePos.X && self.Position.Y == mousePos.Y)
        {
            var TileArray = new Vector2Int[3];
            TileArray[0] = self.Position;
            TileArray[1] = new Vector2Int(self.Position.X + 1, self.Position.Y);
            TileArray[2] = new Vector2Int(self.Position.X + 2, self.Position.Y); //this tile wont be set on fire, and the flameFoot will move to this tile
            return TileArray;
        }

        if (self.Position.X - 2 == mousePos.X && self.Position.Y == mousePos.Y)
        {
            var TileArray = new Vector2Int[3];
            TileArray[0] = self.Position;
            TileArray[1] = new Vector2Int(self.Position.X - 1, self.Position.Y);
            TileArray[2] = new Vector2Int(self.Position.X - 2, self.Position.Y);
            return TileArray;
        }

        if (self.Position.X + 1 == mousePos.X && self.Position.Y == mousePos.Y)
        {
            var TileArray = new Vector2Int[2];
            TileArray[0] = self.Position;
            TileArray[1] = new Vector2Int(self.Position.X + 1, self.Position.Y);
            return TileArray;
        }

        if (self.Position.X - 1 == mousePos.X && self.Position.Y == mousePos.Y)
        {
            var TileArray = new Vector2Int[2];
            TileArray[0] = self.Position;
            TileArray[1] = new Vector2Int(self.Position.X - 1, self.Position.Y);
            return TileArray;
        }

        if (self.Position.X == mousePos.X && self.Position.Y + 2 == mousePos.Y)
        {
            var TileArray = new Vector2Int[3];
            TileArray[0] = self.Position;
            TileArray[1] = new Vector2Int(self.Position.X, self.Position.Y + 1);
            TileArray[2] = new Vector2Int(self.Position.X, self.Position.Y + 2);
            return TileArray;
        }

        if (self.Position.X == mousePos.X && self.Position.Y - 2 == mousePos.Y)
        {
            var TileArray = new Vector2Int[3];
            TileArray[0] = self.Position;
            TileArray[1] = new Vector2Int(self.Position.X, self.Position.Y - 1);
            TileArray[2] = new Vector2Int(self.Position.X, self.Position.Y - 2);
            return TileArray;
        }

        if (self.Position.X == mousePos.X && self.Position.Y + 1 == mousePos.Y)
        {
            var TileArray = new Vector2Int[2];
            TileArray[0] = self.Position;
            TileArray[1] = new Vector2Int(self.Position.X, self.Position.Y + 1);
            return TileArray;
        }

        if (self.Position.X == mousePos.X && self.Position.Y - 1 == mousePos.Y)
        {
            var TileArray = new Vector2Int[2];
            TileArray[0] = self.Position;
            TileArray[1] = new Vector2Int(self.Position.X, self.Position.Y - 1);
            return TileArray;
        }
        return null;
    }
    */

    private Vector2Int[] GetTilesForAssasinTarget(Unit self, Vector2Int mousePos) //For the diagonal tiles it attacks
    {
        var xDistance = Math.Abs(self.Position.X - mousePos.X);
        var yDistance = Math.Abs(self.Position.Y - mousePos.Y);
        if (xDistance == yDistance && xDistance <= self.UnitType.SpecialMoveRange && xDistance >= 0)
        {
            var TileArray = new Vector2Int[3];
            if (self.Position.X < mousePos.X && self.Position.Y < mousePos.Y) //tiles are rightBelow
            {
                for (int i = 0; i < 3; i++)
                {
                    var xy = i + 1;
                    TileArray[i] = new Vector2Int(self.Position.X + i, self.Position.Y + i);
                }
                return TileArray;
            }

            if (self.Position.X < mousePos.X && self.Position.Y > mousePos.Y) //tiles are rightTop
            {
                for (int i = 0; i < 3; i++)
                {
                    var xy = i + 1;
                    TileArray[i] = new Vector2Int(self.Position.X + i, self.Position.Y - i);
                }
            }

            if (self.Position.X > mousePos.X && self.Position.Y < mousePos.Y) //tiles are LeftBelow
            {
                for (int i = 0; i < 3; i++)
                {
                    var xy = i + 1;
                    TileArray[i] = new Vector2Int(self.Position.X - i, self.Position.Y + i);
                }
            }
            if (self.Position.X > mousePos.X && self.Position.Y > mousePos.Y) //tiles are LeftTop
            {
                for (int i = 0; i < 3; i++)
                {
                    var xy = i + 1;
                    TileArray[i] = new Vector2Int(self.Position.X - i, self.Position.Y - i);
                }
            }
        }
        return null;
    }

    private bool CheckIfTargetIsValidGAssasin(Unit target, Unit self, Vector2Int mousePos)
    {
        var TileArray = GetTilesForAssasinTarget(self, mousePos);
        if (TileArray != null)
        {
            for (int i = 0; i < TileArray.Length; i++) //Checks to see if the target is on the tileSet
            {
                if (TileArray[i] == target.Position && target.IsAlive && target.TeamColor != self.TeamColor)
                {
                    return true;
                }
            }
        }
        return false;
    }

    private bool CheckIfTargetIsValidGAssasin(Tower target, Unit self, Vector2Int mousePos)
    {
        var TileArray = GetTilesForAssasinTarget(self, mousePos);
        if (TileArray != null)
        {
            for (int i = 0; i < TileArray.Length; i++) //Checks to see if the target is on the tileSet
            {
                if (TileArray[i] == target.Position && target.IsAlive && target.TeamColor != self.TeamColor)
                {
                    return true;
                }
            }
        }
        return false;
    }

    private void AssasinAbility(Unit self, Vector2Int mousePos) //only checks the 3 tiles from the group
    { //Does not have a doublecheck
        var tiles = GetTilesForAssasinTarget(self, mousePos);
        for (int j = 0; j < tiles.Length; j++)
        {
            for (int l = 0; l < AllTowers.Length; l++)
            {
                if (tiles[j].Equals(AllTowers[l].Position) && AllTowers[l].IsAlive && AllTowers[l].TeamColor != self.TeamColor)
                {
                    HandleAbilityDamage(AllTowers[l], 10);
                }
            }

            for (int i = 0; i < AllUnits.Length; i++)
            {
                if (tiles[j].Equals(AllUnits[i].Position) && AllUnits[i].IsAlive && AllUnits[i].TeamColor != self.TeamColor)
                {
                    HandleAbilityDamage(AllUnits[i], 10);
                }
            }
        }
    }

    private TileEffect[] FlameFootAbility(Unit self, Vector2Int mousePos)
    {
        if (CheckIfTargetIsValidEmptyTile(self, mousePos)) //This is a double check, since the check is also preformed before sending packet
        {
            var tiles = GetTilesForFlameFootTarget(self, mousePos);
            var effectedTiles = new TileEffect[tiles.Length - 1]; //excludes the last tile in the array where flameFoot will move to
            for (int i = 0; i < tiles.Length - 1; i++)
            {
                effectedTiles[i] = new TileEffect(1, 3, tiles[i]);
            }
            self.Position = tiles[tiles.Length -1]; //moves to the last tile in the array
            return effectedTiles;
        }
        return null;
    }

    private void HandleAbilityDamage(Unit target, int damage)
    {
        int damageDealt = damage - target.UnitType.Defense;
        if (damageDealt > 0) //to prevent negative damage from healing target unit
        {
            target.CurrentHealth -= damageDealt;
        }
        if (target.CurrentHealth <= 0)
        {
            target.IsAlive = false;
        }
    }

    private void HandleAbilityDamage(Tower target, int damage)
    {
        int damageDealt = damage - target.Defence;
        if (damageDealt > 0) //to prevent negative damage from healing target tower
        {
            target.TowerCurrentHP -= damageDealt;
        }
        if (target.TowerCurrentHP <= 0)
        {
            target.IsAlive = false;
        }
    }

    private Vector2Int[] GetTilesOpponentUnits(Unit self) //for tileOverlay
    {
        List<Vector2Int> attackableSquares = new List<Vector2Int>();
        for (int i = 0; i < AllUnits.Length; i++)
        {
            if (CheckIfTargetIsValidEnemy(self, AllUnits[i]))
            {
                attackableSquares.Add(AllUnits[i].Position);
            }
        }
        return attackableSquares.ToArray();
    }

    private Vector2Int[] GetTilesOpponentTower(Unit self) //for tileOverlay
    {
        List<Vector2Int> attackableSquares = new List<Vector2Int>();
        for (int i = 0; i < AllTowers.Length; i++)
        {
            if (CheckIfTargetIsValidEnemy(self, AllTowers[i]))
            {
                attackableSquares.Add(AllTowers[i].Position);
            }
        }
        return attackableSquares.ToArray();
    }

    private Vector2Int[] GetTilesDeadAllyUnits(Unit self) //for tileOverlay
    {
        List<Vector2Int> attackableSquares = new List<Vector2Int>();
        for (int i = 0; i < AllUnits.Length; i++)
        {
            if (CheckIfTargetIsValidDeadTeammate(self, AllUnits[i]))
            {
                attackableSquares.Add(AllUnits[i].Position);
            }
        }
        return attackableSquares.ToArray();
    }

    private Vector2Int[] GetTilesSelf(Unit self) //for tileOverlay
    {
        List<Vector2Int> attackableSquares = new List<Vector2Int>();
        attackableSquares.Add(self.Position);
        return attackableSquares.ToArray();
    }

    private Vector2Int[] GetTilesAroundSelf3x3(Unit self) //for tileOverlay and check
    {
        var TileArray = new Vector2Int[9];
        TileArray[0] = new Vector2Int(self.Position.X - 1, self.Position.Y + 1);
        TileArray[1] = new Vector2Int(self.Position.X, self.Position.Y + 1);
        TileArray[2] = new Vector2Int(self.Position.X + 1, self.Position.Y + 1);

        TileArray[3] = new Vector2Int(self.Position.X - 1, self.Position.Y);
        TileArray[4] = new Vector2Int(self.Position.X, self.Position.Y);
        TileArray[5] = new Vector2Int(self.Position.X + 1, self.Position.Y);

        TileArray[6] = new Vector2Int(self.Position.X - 1, self.Position.Y - 1);
        TileArray[7] = new Vector2Int(self.Position.X, self.Position.Y - 1);
        TileArray[8] = new Vector2Int(self.Position.X + 1, self.Position.Y - 1);
        return TileArray;
    }

    private Vector2Int[] GetTilesGrid(Unit self, int boardSizeX, int boardSizeY) //for tileOverlay
    {
        List<Vector2Int> reachableSquares = new List<Vector2Int>();
        for (int x = 0; x <= boardSizeX; x++)
        {
            for (int y = 0; y <= boardSizeY; y++)
            {
                Vector2Int gridPosition = new Vector2Int(x, y);
                if (CheckIfTargetIsValidEmptyTile(self, gridPosition))
                {
                    reachableSquares.Add(gridPosition);
                }
            }
        }
        return reachableSquares.ToArray();
    }

    private Vector2Int[] GetTilesAssasinClick(Unit self) //for tileOverlay
    {
        List<Vector2Int> reachableSquares = new List<Vector2Int>();

        var positionForCheckTopRight = new Vector2Int(self.Position.X + 1, self.Position.Y - 1);
        var positionForCheckTopLeft = new Vector2Int(self.Position.X - 1, self.Position.Y - 1);
        var positionForCheckBottomRight = new Vector2Int(self.Position.X + 1, self.Position.Y + 1);
        var positionForCheckBottomLeft = new Vector2Int(self.Position.X - 1, self.Position.Y + 1);

        var tileSetTopRight = GetTilesForAssasinTarget(self, positionForCheckTopRight);
        var tileSetTopLeft = GetTilesForAssasinTarget(self, positionForCheckTopLeft);
        var tileSetBottomRight = GetTilesForAssasinTarget(self, positionForCheckBottomRight);
        var tileSetBottomLeft = GetTilesForAssasinTarget(self, positionForCheckBottomLeft);

        for (int i = 0; i < tileSetTopRight.Length; i++) //All have the same length, i only picked topright because i had to pick any 1 of them
        {
            reachableSquares.Add(tileSetTopRight[i]);
            reachableSquares.Add(tileSetTopLeft[i]);
            reachableSquares.Add(tileSetBottomRight[i]);
            reachableSquares.Add(tileSetBottomLeft[i]);
        }
        return reachableSquares.ToArray(); //This returns all tiles in the 3 space diagonal shape, even when it can not be targeted
        //The reason for this is that to check all 4 tilesets for all enemy units would need to many for loops and that might cause lag
    }

    private Vector2Int[] GetTilesForFlameFootClick(Unit self) //for tileOverlay
    {
        List<Vector2Int> reachableSquares = new List<Vector2Int>();

        var positionForCheckTop = new Vector2Int(self.Position.X, self.Position.Y - 2);
        var positionForCheckLeft = new Vector2Int(self.Position.X - 2, self.Position.Y);
        var positionForCheckRight = new Vector2Int(self.Position.X + 2, self.Position.Y);
        var positionForCheckBottom = new Vector2Int(self.Position.X, self.Position.Y - 2);

        var tileSetTop = GetTilesForFlameFootTarget(self, positionForCheckTop);
        var tileSetLeft = GetTilesForFlameFootTarget(self, positionForCheckLeft);
        var tileSetRight = GetTilesForFlameFootTarget(self, positionForCheckRight);
        var tileSetBottom = GetTilesForFlameFootTarget(self, positionForCheckBottom);

        for (int i = 1; i < tileSetTop.Length; i++) //All have the same length, i only picked topright because i had to pick any 1 of them
        { //Starts at 1 because we dont want the tile currently occupied by the user, only the tiles it can move to
            if (CheckIfTargetIsValidFlameFoot(self, tileSetTop[i]))
            {
                reachableSquares.Add(tileSetTop[i]);
            }
            if (CheckIfTargetIsValidFlameFoot(self, tileSetLeft[i]))
            {
                reachableSquares.Add(tileSetLeft[i]); ;
            }
            if (CheckIfTargetIsValidFlameFoot(self, tileSetRight[i]))
            {
                reachableSquares.Add(tileSetRight[i]);
            }
            if (CheckIfTargetIsValidFlameFoot(self, tileSetBottom[i]))
            {
                reachableSquares.Add(tileSetBottom[i]);
            }
        }
        return reachableSquares.ToArray();
    }

    private void CreatePacket(bool isBeginningPlayer, int abiltyUserID, Vector2Int mousePos)
    {
        SocketClient.Instance.SendDataPacket(new SpecialAbilityPacket()
        {
            GameData = new GameData()
            {
                RoomId = SocketClient.Instance.RoomId,
                IsBeginningPlayer = isBeginningPlayer
            },
            AttackingUnitId = abiltyUserID,
            X = mousePos.X,
            Y = mousePos.Y
        });
    }

    private bool CheckIfSpaceEmpty(Vector2Int tile)
    {
        for (var i = 0; i < AllUnits.Length; i++) //Checks if tile is occupied
        {
            if (AllUnits[i].Position.Equals(tile))
            {
                return false;
            }
        }

        for (var i = 0; i < AllTowers.Length; i++)
        {
            if (AllTowers[i].Position.Equals(tile)) //Checks if tile is occupied
            {
                return false;
            }
        }
        return true;
    }

    private Unit GetSelectedUnit(int selectedUnit) //Gets selected Unit based on _selectedUnit
    {
        return AllUnits[selectedUnit];
    }

    private bool GetIsBeginningPlayerFromUnit(Unit unit)
    {
        if (unit.TeamColor == TeamColor.Blue) //blue always begins
        {
            return true;
        }
        return false;
    }

    //I placed the functions for abilities in unit manager, if this does not work well feel free to move them to another file
    //In GameState in the inputhelper, check if mouse is clicked and check turnState, then call the event to preform the right SendPacket
    //In GameState, there needs to be a function that when it recieves the packet calls an event for preforming the ability

    //Each UnitType should have their own 2 events, so the correct SendPacket and PreformAbility funcs will be called
    //when the Send event is called, both the _selectedUnit int and the mousePos vector2int need to be brought over to the function
    //when the Recieve event is called, the datapacket needs to be brought over to the function

    //public void SendPacket(){} LoopTrough all Units and Towers, check if its a valid target and sends a packet
    //public void RecievePacket(){} Use packet to identify the user and target, then preforms the ability

    //The wizard ability needs to access and replace the turnOrder array and the Beginning/Secondplayer Units array from GameState
    //The fireFoot ability needs to access and replace the EffectedTiles array from GameState
    //I think this can be done by preforming 'unitManager.gameState = this' in the GameState and making get/set functions but i am not sure if this is how it works
    //For now, the version of the arrays at the start of the match get copied into the unitManager, the abilities only update these copies.
    //Either the original arrays in GameState need to get updated aswell, or the abilities need to use directly accessed arrays from GameState using 'unitManager.gameState = this'
    //TODO: use events for the tileOverlay

    private void SendPacketKamikaze(Vector2Int mousePos, int selectedUnit)
    {
        var abilityUsingUnit = GetSelectedUnit(selectedUnit);
        var isBeginningPlayer = GetIsBeginningPlayerFromUnit(abilityUsingUnit);
        var targetUnit = CheckMouseCollisionUnits(mousePos);
        var targetTower = CheckMouseCollisionTowers(mousePos);

        if (targetUnit != null)
        {
            if (CheckIfTargetIsValidEnemy(abilityUsingUnit, targetUnit))
            {
                CreatePacket(isBeginningPlayer, selectedUnit, mousePos);
                return;
            }
        }

        if (targetTower != null)
        {
            if (CheckIfTargetIsValidEnemy(abilityUsingUnit, targetTower))
            {
                CreatePacket(isBeginningPlayer, selectedUnit, mousePos);
                return;
            }
        }
    }

    private void RecievePacketKamikaze(SpecialAbilityPacket specialAbilityPacket)
    {
        var abilityUsingUnit = GetSelectedUnit(specialAbilityPacket.AttackingUnitId);
        var targetUnit = GetTargetFromPacketUnit(specialAbilityPacket);
        var targetTower = GetTargetFromPacketTower(specialAbilityPacket);

        if (targetUnit != null)
        {
            KamikazeAbility(abilityUsingUnit, targetUnit);
            return;
        }

        if (targetTower != null)
        {
            KamikazeAbility(abilityUsingUnit, targetTower);
            return;
        }
    }

    private void SendPacketReviver(Vector2Int mousePos, int selectedUnit)
    {
        var abilityUsingUnit = GetSelectedUnit(selectedUnit);
        var isBeginningPlayer = GetIsBeginningPlayerFromUnit(abilityUsingUnit);
        var targetUnit = CheckMouseCollisionUnits(mousePos);

        if (targetUnit == null)
        {
            return;
        }

        if (CheckIfTargetIsValidDeadTeammate(abilityUsingUnit, targetUnit))
        {
            CreatePacket(isBeginningPlayer, selectedUnit, mousePos);
            return;
        }
    }

    private void RecievePacketReviver(SpecialAbilityPacket specialAbilityPacket)
    {
        var abilityUsingUnit = GetSelectedUnit(specialAbilityPacket.AttackingUnitId);
        var targetUnit = GetTargetFromPacketUnit(specialAbilityPacket);

        if (targetUnit == null)
        {
            return;
        }
        ReviverAbility(abilityUsingUnit, targetUnit);
    }

    private void SendPacketKnight(Vector2Int mousePos, int selectedUnit)
    {
        var abilityUsingUnit = GetSelectedUnit(selectedUnit);
        var isBeginningPlayer = GetIsBeginningPlayerFromUnit(abilityUsingUnit);
        var targetUnit = CheckMouseCollisionUnits(mousePos);

        if (targetUnit == null)
        {
            return;
        }

        if (CheckIfTargetIsValidEnemy(abilityUsingUnit, targetUnit))
        {
            CreatePacket(isBeginningPlayer, selectedUnit, mousePos);
            return;
        }
    }

    private void RecievePacketKnight(SpecialAbilityPacket specialAbilityPacket)
    {
        var abilityUsingUnit = GetSelectedUnit(specialAbilityPacket.AttackingUnitId);
        var targetUnit = GetTargetFromPacketUnit(specialAbilityPacket);

        if (targetUnit == null)
        {
            return;
        }
        KnightAbility(abilityUsingUnit, targetUnit);
    }

    private void SendPacketGreekGod(Vector2Int mousePos, int selectedUnit)
    {
        var abilityUsingUnit = GetSelectedUnit(selectedUnit);
        var isBeginningPlayer = GetIsBeginningPlayerFromUnit(abilityUsingUnit);
        var targetUnit = CheckMouseCollisionUnits(mousePos);

        if (targetUnit == null)
        {
            return;
        }

        if (CheckIfTargetIsValid3x3Ally(abilityUsingUnit, targetUnit))
        {
            CreatePacket(isBeginningPlayer, selectedUnit, mousePos);
            return;
        }
    }

    private void RecievePacketGreekGod(SpecialAbilityPacket specialAbilityPacket)
    {
        var targetUnit = GetTargetFromPacketUnit(specialAbilityPacket); //for double check
        var abilityUsingUnit = GetSelectedUnit(specialAbilityPacket.AttackingUnitId);
        GreekGodAbility(abilityUsingUnit, targetUnit);
    }

    private void SendPacketYeti(Vector2Int mousePos, int selectedUnit)
    {
        var abilityUsingUnit = GetSelectedUnit(selectedUnit);
        var isBeginningPlayer = GetIsBeginningPlayerFromUnit(abilityUsingUnit);
        var targetUnit = CheckMouseCollisionUnits(mousePos);

        if (targetUnit == null)
        {
            return;
        }

        if (CheckIfTargetIsValid3x3Enemy(abilityUsingUnit, targetUnit))
        {
            CreatePacket(isBeginningPlayer, selectedUnit, mousePos);
            return;
        }
    }

    private void RecievePacketYeti(SpecialAbilityPacket specialAbilityPacket)
    {
        var targetUnit = GetTargetFromPacketUnit(specialAbilityPacket); //for double check
        var abilityUsingUnit = GetSelectedUnit(specialAbilityPacket.AttackingUnitId);
        YetiAbility(abilityUsingUnit, targetUnit);
    }

    private void SendPacketGolem(Vector2Int mousePos, int selectedUnit)
    {
        var abilityUsingUnit = GetSelectedUnit(selectedUnit);
        var isBeginningPlayer = GetIsBeginningPlayerFromUnit(abilityUsingUnit);
        var targetUnit = CheckMouseCollisionUnits(mousePos);

        if (targetUnit == null)
        {
            return;
        }

        if (CheckIfTargetIsValidSelf(abilityUsingUnit, targetUnit))
        {
            CreatePacket(isBeginningPlayer, selectedUnit, mousePos);
            return;
        }
    }

    private void RecievePacketGolem(SpecialAbilityPacket specialAbilityPacket)
    {
        var abilityUsingUnit = GetSelectedUnit(specialAbilityPacket.AttackingUnitId);
        GolemAbility(abilityUsingUnit);
    }

    private void SendPacketWizard(Vector2Int mousePos, int selectedUnit)
    {
        var abilityUsingUnit = GetSelectedUnit(selectedUnit);
        var isBeginningPlayer = GetIsBeginningPlayerFromUnit(abilityUsingUnit);

        if (CheckIfTargetIsValidEmptyTile(abilityUsingUnit, mousePos))
        {
            CreatePacket(isBeginningPlayer, selectedUnit, mousePos);
            return;
        }
    }

    private void RecievePacketWizard(SpecialAbilityPacket specialAbilityPacket)
    {
        var abilityUsingUnit = GetSelectedUnit(specialAbilityPacket.AttackingUnitId);
        var targetTile = new Vector2Int(specialAbilityPacket.X, specialAbilityPacket.Y);

        WizardAbility(abilityUsingUnit, targetTile);
    }

    private void SendPacketFireFoot(Vector2Int mousePos, int selectedUnit)
    {
        var abilityUsingUnit = GetSelectedUnit(selectedUnit);
        var isBeginningPlayer = GetIsBeginningPlayerFromUnit(abilityUsingUnit);

        if (CheckIfTargetIsValidFlameFoot(abilityUsingUnit, mousePos))
        {
            CreatePacket(isBeginningPlayer, selectedUnit, mousePos);
            return;
        }
    }

    private void RecievePacketFireFoot(SpecialAbilityPacket specialAbilityPacket)
    {
        var abilityUsingUnit = GetSelectedUnit(specialAbilityPacket.AttackingUnitId);
        var targetTile = new Vector2Int(specialAbilityPacket.X, specialAbilityPacket.Y);

        var fireTilesArray = FlameFootAbility(abilityUsingUnit, targetTile);
        if (fireTilesArray == null)
        {
            return;
        }
        var newEffectedTiles = AddTilesToArray(tileEffects, fireTilesArray); //Adds new tiles to the tileEffects array from UnitManager
        tileEffects = newEffectedTiles; //Replaces tileEffects array in UnitManager
        //TODO: replace effectedTiles array in GameState with newEffectedTiles
    }

    private void SendPacketAssasin(Vector2Int mousePos, int selectedUnit)
    {
        var abilityUsingUnit = GetSelectedUnit(selectedUnit);
        var isBeginningPlayer = GetIsBeginningPlayerFromUnit(abilityUsingUnit);
        var targetUnit = CheckMouseCollisionUnits(mousePos);
        var targetTower = CheckMouseCollisionTowers(mousePos);

        if (targetUnit != null)
        {
            if (CheckIfTargetIsValidGAssasin(targetUnit, abilityUsingUnit, mousePos))
            {
                CreatePacket(isBeginningPlayer, selectedUnit, mousePos);
                return;
            }
        }

        if (targetTower != null)
        {
            if (CheckIfTargetIsValidGAssasin(targetTower, abilityUsingUnit, mousePos))
            {
                CreatePacket(isBeginningPlayer, selectedUnit, mousePos);
                return;
            }
        }
    }

    private void RecievePacketAssasin(SpecialAbilityPacket specialAbilityPacket)
    {
        var abilityUsingUnit = GetSelectedUnit(specialAbilityPacket.AttackingUnitId);
        var mousePos = new Vector2Int(specialAbilityPacket.X, specialAbilityPacket.Y);

        AssasinAbility(abilityUsingUnit, mousePos);
    }
}
