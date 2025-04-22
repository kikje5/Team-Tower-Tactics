using System.Collections.Generic;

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
    public UnitType HammerGuy;
    public UnitType TileInterupter;
    public UnitType Wizard;
    public UnitType GreekGod;


    public UnitManager()
    {
        Kamikaze = new UnitType("kamikaze", null, UnitCoreClass.Attack, 15, 5, 0, 20, 3, 1, 1, null);
        FireFoot = new UnitType("FireFoot", null, UnitCoreClass.Attack, 15, 8, 0, 17, 3, 1, 1, null);
        Assasin = new UnitType("Assasin", null, UnitCoreClass.Attack, 15, 6, 0, 18, 3, 1, 3, null);
        Teleporter = new UnitType("Teleporter", null, UnitCoreClass.Attack, 10, 8, 0, 19, 4, 1, 1, null);

        Golem = new UnitType("Golem", null, UnitCoreClass.Defence, 5, 20, 5, 8, 1, 1, 1, null);


        //name,sprite,core,dmg,hp,df,ini,move,attckrn,spcrng,spc
    }
}
