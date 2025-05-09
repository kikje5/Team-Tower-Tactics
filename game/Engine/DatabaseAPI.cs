namespace Blok3Game.Engine;

using System;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using Blok3Game.Engine.JSON;
using Blok3Game.Engine.SocketIOClient;

public static class DatabaseAPI
{
	private static SocketClient socketClient = SocketClient.Instance;

	private static string toHexString(byte[] bytes)
	{
		string hexString = "";
		foreach (byte b in bytes)
		{
			hexString += b.ToString("X2");
		}
		return hexString;
	}

	private static string generateSalt()
	{
		Random random = new Random();
		byte[] salt = new byte[16];
		random.NextBytes(salt);
		return toHexString(salt);
	}

	private static string hashPassword(string password, string salt)
	{
		using (SHA256 sha256 = SHA256.Create())
		{
			byte[] saltedPassword = System.Text.Encoding.UTF8.GetBytes(password + salt);
			byte[] hash = sha256.ComputeHash(saltedPassword);
			return toHexString(hash);
		}
	}

	private static Action<CreateUser> _onUserCreated = null;
	public static void CreateUser(string name, string password, Action<CreateUser> onUserCreated)
	{
		string salt = generateSalt();
		string passwordDigest = hashPassword(password, salt);
		Console.WriteLine("Creating user with name: " + name);
		Console.WriteLine("Salt: " + salt);
		Console.WriteLine("Password Digest: " + passwordDigest);
		CreateUser createUser = new CreateUser
		{
			Name = name,
			PasswordDigest = passwordDigest,
			Salt = salt
		};
		socketClient.SubscribeToDataPacket<CreateUser>(CUUnsubscriber);
		socketClient.SubscribeToDataPacket(onUserCreated);
		socketClient.SendDataPacket(createUser);
	}

	private static void CUUnsubscriber(CreateUser createUser)
	{
		socketClient.UnsubscribeFromDataPacket<CreateUser>(CUUnsubscriber);
		socketClient.UnsubscribeFromDataPacket(_onUserCreated);
		_onUserCreated = null;
	}

	private static Action<LoginToUser> _onUserLoggedIn = null;
	public static void LoginToUser(string name, string password, Action<LoginToUser> onUserLoggedIn)
	{
		_onUserLoggedIn = onUserLoggedIn;
		Console.WriteLine("Logging in user with name: " + name);
		Console.WriteLine("Password: " + password);
		GetUserSalt(name, (GetUserSalt getUserSalt) =>
		{
			string passwordDigest = hashPassword(password, getUserSalt.Salt);

			LoginToUser loginUser = new LoginToUser
			{
				Name = name,
				PasswordDigest = passwordDigest
			};
			socketClient.SubscribeToDataPacket<LoginToUser>(LUUnsubscriber);
			socketClient.SubscribeToDataPacket(onUserLoggedIn);
			socketClient.SendDataPacket(loginUser);
		});
	}

	private static void LUUnsubscriber(LoginToUser loginToUser)
	{
		socketClient.UnsubscribeFromDataPacket<LoginToUser>(LUUnsubscriber);
		socketClient.UnsubscribeFromDataPacket(_onUserLoggedIn);
		_onUserLoggedIn = null;
	}

	public static void DeleteUser(string name, string password, Action<DeleteUser> onUserDeleted)
	{
		Console.WriteLine("Deleting user with name: " + name);
		Console.WriteLine("Password: " + password);
		GetUserSalt(name, (GetUserSalt getUserSalt) =>
		{
			string passwordDigest = hashPassword(password, getUserSalt.Salt);
			Console.WriteLine("Password Digest: " + passwordDigest);

			DeleteUser deleteUser = new DeleteUser
			{
				Name = name,
				PasswordDigest = passwordDigest
			};
			socketClient.SubscribeToDataPacket(onUserDeleted);
			socketClient.SendDataPacket(deleteUser);
		});
		;
	}


	private static Action<GetUserSalt> _onUserSaltReceived = null;
	private static void GetUserSalt(string name, Action<GetUserSalt> onUserSaltReceived)
	{
		Console.WriteLine("Getting user salt for user with name: " + name);
		_onUserSaltReceived = onUserSaltReceived;
		GetUserSalt getUserSalt = new GetUserSalt
		{
			Name = name

		};
		socketClient.SubscribeToDataPacket<GetUserSalt>(GUSUnsubscriber);
		socketClient.SubscribeToDataPacket(_onUserSaltReceived);
		socketClient.SendDataPacket(getUserSalt);
	}

	private static void GUSUnsubscriber(GetUserSalt getUserSalt)
	{
		socketClient.UnsubscribeFromDataPacket<GetUserSalt>(GUSUnsubscriber);
		socketClient.UnsubscribeFromDataPacket(_onUserSaltReceived);
		_onUserSaltReceived = null;
	}

}