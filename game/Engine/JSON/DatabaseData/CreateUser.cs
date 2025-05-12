namespace Blok3Game.Engine.JSON
{
	public class CreateUser : DataPacket
	{
		public string Name { get; set; }

		public string PasswordDigest { get; set; }

		public string Salt { get; set; }

		public bool UserWasCreated { get; set; }

		public CreateUser() : base()
		{
			EventName = "create user";
		}
	}
}
