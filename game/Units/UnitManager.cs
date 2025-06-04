using System.Collections.Generic;

namespace Blok3Game.Units;

public class UnitManager
{
    public List<UnitType> UnitsList = new List<UnitType>();
    public UnitType Kamikaze;
    public UnitType FireFoot;
    public UnitType Assasin;
    public UnitType Banshee;
    public UnitType Golem;
    public UnitType Yeti;
    public UnitType KnightGuy;
    public UnitType TileInterupter;
    public UnitType Wizard;
    public UnitType GreekGod;

    public UnitManager()
    {
        //name, sprite, core, damage, health, defence, initiative, movement, attackrange, specialrange, special

        Kamikaze = new UnitType("kamikaze", "Images/Units/BlueKamikaze", UnitCoreClass.Attack, 15, 5, 0, 20, 3, 1, 1, null);
        FireFoot = new UnitType("FireFoot", null, UnitCoreClass.Attack, 15, 8, 0, 17, 3, 1, 1, null);
        Assasin = new UnitType("Assasin", null, UnitCoreClass.Attack, 15, 6, 0, 18, 3, 1, 3, null);
        Banshee = new UnitType("Banshee", "Images/Units/Banshee", UnitCoreClass.Attack, 10, 8, 0, 19, 4, 1, 1, null);

        Kamikaze = new UnitType("kamikaze", "Images/Units/BlueKamikaze", "Images/Units/RedKamikaze", UnitCoreClass.Attack, 15, 5, 0, 20, 3, 1, 1, null);
        FireFoot = new UnitType("FireFoot", null, null, UnitCoreClass.Attack, 15, 8, 0, 17, 3, 1, 1, null);
        Assasin = new UnitType("Assasin", null, null, UnitCoreClass.Attack, 15, 6, 0, 18, 3, 1, 3, null);
        Banshee = new UnitType("Banshee", "Image/Units/Banshee", null, UnitCoreClass.Attack, 10, 8, 0, 19, 4, 1, 1, null);


        Golem = new UnitType("Golem", null, null, UnitCoreClass.Defence, 5, 20, 5, 8, 1, 1, 1, null);
        Yeti = new UnitType("Yeti", "Images/Units/Yeti", null, UnitCoreClass.Defence, 5, 20, 5, 6, 1, 1, 1, null);
        KnightGuy = new UnitType("KnightGuy", "Images/Units/BlueKnight", "Images/Units/RedKnight", UnitCoreClass.Defence, 10, 20, 5, 5, 2, 1, 1, null);

        TileInterupter = new UnitType("TileInterupter", null, null, UnitCoreClass.Support, 5, 13, 2, 13, 2, 1, 1, null);
        Wizard = new UnitType("Wizard", "Images/Units/BlueWizard", null, UnitCoreClass.Support, 5, 12, 2, 12, 1, 1, 1, null);
        GreekGod = new UnitType("GreekGod", null, null, UnitCoreClass.Support, 5, 12, 2, 11, 2, 1, 1, null);
        //All units currently only have an attack range of 1
        //Sprites are null for now
        //special ability range is 1 and the ability is null for now

        UnitsList.Add(Kamikaze);
        UnitsList.Add(FireFoot);
        UnitsList.Add(Assasin);
        UnitsList.Add(Banshee);

        UnitsList.Add(Golem);
        UnitsList.Add(Yeti);
        UnitsList.Add(KnightGuy);

        UnitsList.Add(TileInterupter);
        UnitsList.Add(Wizard);
        UnitsList.Add(GreekGod);
    }
}
