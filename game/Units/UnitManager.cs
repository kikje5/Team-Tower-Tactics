using System;
using System.Collections.Generic;
using Blok3Game.Engine.GameObjects;
using Blok3Game.Engine.JSON;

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
    public UnitType GreekGod;
    public Dictionary<string, Action<GameObject>> SpecialKamikaze;

    public UnitManager()
    {
        //name, sprite, core, damage, health, defence, initiative, movement, attackrange, specialrange, special
        Kamikaze = new UnitType("kamikaze", "Images/Units/BlueKamikaze", UnitCoreClass.Attack, 15, 5, 0, 20, 3, 1, 1, null);
        FireFoot = new UnitType("FireFoot", null, UnitCoreClass.Attack, 15, 8, 0, 17, 3, 1, 1, null);
        Assasin = new UnitType("Assasin", null, UnitCoreClass.Attack, 15, 6, 0, 18, 3, 1, 3, null);
        Teleporter = new UnitType("Teleporter", null, UnitCoreClass.Attack, 10, 8, 0, 19, 4, 1, 1, null);

        Golem = new UnitType("Golem", null, UnitCoreClass.Defence, 5, 20, 5, 8, 1, 1, 1, null);
        Yeti = new UnitType("Yeti", null, UnitCoreClass.Defence, 5, 20, 5, 6, 1, 1, 1, null);
        KnightGuy = new UnitType("KnightGuy", "Images/Units/RedKnight", UnitCoreClass.Defence, 10, 20, 5, 5, 2, 1, 1, null);

        TileInterupter = new UnitType("TileInterupter", null, UnitCoreClass.Support, 5, 13, 2, 13, 2, 1, 1, null);
        Wizard = new UnitType("Wizard", null, UnitCoreClass.Support, 5, 12, 2, 12, 1, 1, 1, null);
        GreekGod = new UnitType("GreekGod", null, UnitCoreClass.Support, 5, 12, 2, 11, 2, 1, 1, null);
        //All units currently only have an attack range of 1
        //Sprites are null for now
        //special ability range is 1 and the ability is null for now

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
        SpecialKamikaze = new Dictionary<string, Action<GameObject>>();
    }
}
