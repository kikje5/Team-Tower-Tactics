namespace Blok3Game.Engine.JSON
{
	public class AddLoss : DataPacket
	{
		public string Name { get; set; }

		public int LossCount { get; set; }

        public bool AddedLoss { get; set; }

		public AddLoss() : base()
        {
            EventName = "Add Loss";
        }
	}
}
