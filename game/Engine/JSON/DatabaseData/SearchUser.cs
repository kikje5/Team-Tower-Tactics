namespace Blok3Game.Engine.JSON
{
	public class SearchUser : DataPacket
	{
		public string Name { get; set; }
		public bool SearchWasSuccessful { get; set; }


		public SearchUser() : base()
		{
			EventName = "search for user";
		}
	}
}
