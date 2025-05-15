namespace Blok3Game.Engine.JSON
{
	public class GetUserSalt : DataPacket
	{
		public string Name { get; set; }

		public string Salt { get; set; }


		public GetUserSalt() : base()
		{
			EventName = "get user salt";
		}
	}
}
