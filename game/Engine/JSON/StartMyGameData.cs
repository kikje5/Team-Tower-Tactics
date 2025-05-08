namespace Blok3Game.Engine.JSON
{
	public class StartMyGameData : DataPacket
	{
		public string RoomId { get; set; }
		public string UserId { get; set; }
		public bool IsBeginningPlayer { get; set; }

		public StartMyGameData() : base()
		{
			EventName = "start my game";
		}
	}
}