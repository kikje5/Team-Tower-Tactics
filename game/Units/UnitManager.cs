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

        Kamikaze = new UnitType("kamikaze", "Images/Units/BlueKamikaze", "Images/Units/RedKamikaze", UnitCoreClass.Attack, 15, 5, 0, 20, 3, 1, 1, null, 1);
        FireFoot = new UnitType("FireFoot", null, null, UnitCoreClass.Attack, 15, 8, 0, 17, 3, 1, 1, null, 2);
        Assasin = new UnitType("Assasin", null, null, UnitCoreClass.Attack, 15, 6, 0, 18, 3, 1, 3, null, 3);
        Banshee = new UnitType("Banshee", "Images/Units/Banshee", "Images/Units/Banshee", UnitCoreClass.Attack, 10, 8, 0, 19, 4, 1, 1, null, 4);

        Golem = new UnitType("Golem", null, null, UnitCoreClass.Defence, 5, 20, 5, 8, 1, 1, 1, null, 5);
        Yeti = new UnitType("Yeti", "Images/Units/Yeti", "Images/Units/Yeti", UnitCoreClass.Defence, 5, 20, 5, 6, 1, 1, 1, null, 6); // Yeti needs to have a redsprite
        KnightGuy = new UnitType("KnightGuy", "Images/Units/BlueKnight", "Images/Units/RedKnight", UnitCoreClass.Defence, 10, 20, 5, 5, 2, 1, 1, null, 7);

        TileInterupter = new UnitType("TileInterupter", null, null, UnitCoreClass.Support, 5, 13, 2, 13, 2, 1, 1, null, 8);
        Wizard = new UnitType("Wizard", "Images/Units/BlueWizard", "Images/Units/BlueWizard", UnitCoreClass.Support, 5, 12, 2, 12, 1, 1, 1, null, 9); // wizard needs to have a redsprite
        GreekGod = new UnitType("GreekGod", null, null, UnitCoreClass.Support, 5, 12, 2, 11, 2, 1, 1, null, 10);
        //All units currently only have an attack range of 1
        //Sprites are null for now
        //special ability range is 1 and the ability is null for now g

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
