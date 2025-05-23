namespace Blok3Game.Engine.JSON
{
	public class GetWin : DataPacket
	{
		public string Name { get; set; }

		public int WinCount { get; set; }

        public bool GotWin { get; set; }

		public GetWin() : base()
        {
            EventName = "Get Win";
        }
	}
}
