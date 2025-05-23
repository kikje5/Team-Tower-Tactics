namespace Blok3Game.Engine.JSON
{
	public class LoginToUser : DataPacket
	{
		public string Name { get; set; }

		public string PasswordDigest { get; set; }

		public bool LoginWasSuccessful { get; set; }


		public LoginToUser() : base()
		{
			EventName = "login to user";
		}
	}
}
