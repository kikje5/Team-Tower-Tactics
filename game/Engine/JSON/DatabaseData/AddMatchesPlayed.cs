namespace Blok3Game.Engine.JSON
{
	public class AddMatchesPlayed : DataPacket
	{
		public string Name { get; set; }

		public int MatchesPlayedCount { get; set; }

        public bool AddedMatchesPlayed { get; set; }

		public AddMatchesPlayed() : base()
        {
            EventName = "Add Matches Played";
        }
	}
}
