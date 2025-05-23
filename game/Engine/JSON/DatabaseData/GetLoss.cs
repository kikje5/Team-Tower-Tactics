namespace Blok3Game.Engine.JSON
{
	public class GetLoss : DataPacket
	{
		public string Name { get; set; }

		public int LossCount { get; set; }

        public bool GotLoss { get; set; }

		public GetLoss() : base()
        {
            EventName = "Get Loss";
        }
	}
}
