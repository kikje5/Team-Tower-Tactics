namespace Blok3Game.Engine.JSON
{
	public class DeleteUser : DataPacket
	{
		public string Name { get; set; }

		public string PasswordDigest { get; set; }

		public bool UserWasDeleted { get; set; }

		public DeleteUser() : base()
		{
			EventName = "delete user";
		}
	}
}
