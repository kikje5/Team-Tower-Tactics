namespace Blok3Game.Engine.JSON
{
	public class AddWin : DataPacket
	{
		public string Name { get; set; }

		public int WinCount { get; set; }

        public bool AddedWin { get; set; }

		public AddWin() : base()
        {
            EventName = "Add win";
        }
	}
}
