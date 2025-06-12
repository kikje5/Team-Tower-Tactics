using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Blok3Game.Engine;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.JSON;
using Blok3Game.Engine.SocketIOClient;
using Blok3Game.GameStates;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Blok3Game.Units;

public enum UnitTypes
{
    Kamikaze,
    FireFoot,
    Assasin,
    Teleporter,
    Golem,
    Yeti,
    KnightGuy,
    TileInterupter,
    Wizard,
    WizardSummon,
    GreekGod,
    Reviver
}

public class UnitManager
{
    public List<UnitType> UnitsList;
    public UnitType Kamikaze;
    public UnitType FireFoot;
    public UnitType Assasin;
    public UnitType Banshee;
    public UnitType Teleporter;
    public UnitType Golem;
    public UnitType Yeti;
    public UnitType KnightGuy;
    public UnitType TileInterupter;
    public UnitType Wizard;
    public UnitType WizardSummon;
    public UnitType GreekGod;
    public UnitType Reviver;
    public GameState gameState;

    public static UnitManager instance;

    //public Dictionary<string, Action<GameObjectList>> SpecialKamikaze;

    public UnitManager()
    {
        Dictionary<UnitTypes, SpecialAction> SpecialActions = SpecialActionManager.instance.SpecialActions;
        //name, sprite, core, damage, health, defence, initiative, movement, attackrange, specialrange, special


        Golem = new UnitType("Golem", "Images/Units/BlueKamikaze", "Images/Units/BlueKamikaze", UnitCoreClass.Defence, 5, 20, 5, 8, 1, 1, 1, SpecialActions[UnitTypes.Golem], 1, 3, 5);
        Yeti = new UnitType("Yeti", "Images/Units/Yeti", "Images/Units/Yeti", UnitCoreClass.Defence, 5, 20, 5, 6, 1, 1, 2, SpecialActions[UnitTypes.Yeti], 1, 3, 6);
        KnightGuy = new UnitType("KnightGuy", "Images/Units/BlueKnight", "Images/Units/RedKnight", UnitCoreClass.Defence, 10, 20, 5, 5, 2, 1, 1, SpecialActions[UnitTypes.KnightGuy], 1, 1, 7);

        Kamikaze = new UnitType("kamikaze", "Images/Units/BlueKamikaze", "Images/Units/RedKamikaze", UnitCoreClass.Attack, 15, 5, 0, 20, 3, 1, 1, SpecialActions[UnitTypes.Kamikaze], 1, 3, 1);
        FireFoot = new UnitType("FireFoot", null, null, UnitCoreClass.Attack, 15, 8, 0, 17, 3, 1, 1, SpecialActions[UnitTypes.FireFoot], 1, 3, 2);
        Assasin = new UnitType("Assasin", null, null, UnitCoreClass.Attack, 15, 6, 0, 18, 3, 1, 3, SpecialActions[UnitTypes.Assasin], 1, 3, 3);
        Banshee = new UnitType("Banshee", "Images/Units/Banshee", "Images/Units/Banshee", UnitCoreClass.Attack, 10, 8, 0, 19, 4, 1, 1, SpecialActions[UnitTypes.Golem], 1, 3, 4); //banshee doesnt exist

        TileInterupter = new UnitType("TileInterupter", null, null, UnitCoreClass.Support, 5, 13, 2, 13, 2, 1, 1, SpecialActions[UnitTypes.TileInterupter], 1, 0, 8);
        Wizard = new UnitType("Wizard", "Images/Units/BlueWizard", "Images/Units/BlueWizard", UnitCoreClass.Support, 5, 12, 2, 12, 1, 1, 1, SpecialActions[UnitTypes.Wizard], 1, 4, 9);
        GreekGod = new UnitType("GreekGod", "Images/Units/BlueKamikaze", "Images/Units/BlueKamikaze", UnitCoreClass.Support, 5, 12, 2, 11, 2, 1, 2, SpecialActions[UnitTypes.GreekGod], 1, 3, 10);
        Reviver = new UnitType("Reviver",  "Images/Units/BlueKamikaze", "Images/Units/BlueKamikaze", UnitCoreClass.Support, 5, 10, 3, 7, 2, 1, 20, SpecialActions[UnitTypes.Reviver], 1, 2, 11);

        WizardSummon = new UnitType("Skeleton", null, null, UnitCoreClass.Support, 5, 5, 0, 0, 2, 1, 0, null, 1, 0, 12);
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


        UnitsList = new List<UnitType>
        {
            Kamikaze,
            FireFoot,
            Assasin,
            Teleporter,
            Golem,
            Yeti,
            KnightGuy,
            TileInterupter,
            Wizard,
            GreekGod
        };

        instance = this;
    }
}
