namespace Blok3Game.Engine.JSON
{
	public class GetMatchesPlayed : DataPacket
	{
		public string Name { get; set; }

		public int MatchesPlayedCount { get; set; }

        public bool GotMatchesPlayed { get; set; }

		public GetMatchesPlayed() : base()
        {
            EventName = "Get Matches Played";
        }
	}
}
