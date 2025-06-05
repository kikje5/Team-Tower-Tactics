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
    public GameState gameState;

    public static UnitManager instance;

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

        instance = this;
    }
}
