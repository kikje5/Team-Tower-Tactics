namespace Blok3Game.Engine;

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using Blok3Game.Engine.JSON;
using Blok3Game.Engine.SocketIOClient;

public class DatabaseAPI
{
	private readonly SocketClient socketClient;
	static bool GotStatsBefore = false;
	static bool DidSearchBefore = false;
	private static DatabaseAPI _instance = null;
	public static DatabaseAPI Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new DatabaseAPI();
			}
			return _instance;
		}
	}
	private DatabaseAPI()
	{
		socketClient = SocketClient.Instance;

		onUserCreatedActions = new Dictionary<string, Action<CreateUser>>();
		onUserLoggedInActions = new Dictionary<string, Action<LoginToUser>>();
		onUserDeletedActions = new Dictionary<string, Action<DeleteUser>>();
		onUserSaltReceivedActions = new Dictionary<string, Action<GetUserSalt>>();
		onAddUserLossActions = new Dictionary<string, Action<AddLoss>>();
		onAddUserGetLossesActions = new Dictionary<string, Action<GetLoss>>();
		onAddUserWinActions = new Dictionary<string, Action<AddWin>>();
		onAddUserGetWinsActions = new Dictionary<string, Action<GetWin>>();
		onAddUserMatchesPlayedActions = new Dictionary<string, Action<AddMatchesPlayed>>();
		onAddUserGetMatchesPlayedActions = new Dictionary<string, Action<GetMatchesPlayed>>();
		onSearchUserActions = new Dictionary<string, Action<SearchUser>>();

		socketClient.SubscribeToDataPacket<CreateUser>(OnCreateUserReceived);
		socketClient.SubscribeToDataPacket<LoginToUser>(OnLoginToUserReceived);
		socketClient.SubscribeToDataPacket<DeleteUser>(OnDeleteUserReceived);
		socketClient.SubscribeToDataPacket<GetUserSalt>(OnGetUserSaltReceived);
		socketClient.SubscribeToDataPacket<AddLoss>(OnAddUserLoss);
		socketClient.SubscribeToDataPacket<GetLoss>(OnGetUserLoss);
		socketClient.SubscribeToDataPacket<AddWin>(OnAddUserWin);
		socketClient.SubscribeToDataPacket<GetWin>(OnGetUserWin);
		socketClient.SubscribeToDataPacket<AddMatchesPlayed>(OnAddUserMatchesPlayed);
		socketClient.SubscribeToDataPacket<GetMatchesPlayed>(OnGetUserMatchesPlayed);
		socketClient.SubscribeToDataPacket<SearchUser>(OnSearchUser);
	}

	private Dictionary<string, Action<CreateUser>> onUserCreatedActions;
	private Dictionary<string, Action<LoginToUser>> onUserLoggedInActions;
	private Dictionary<string, Action<DeleteUser>> onUserDeletedActions;
	private Dictionary<string, Action<GetUserSalt>> onUserSaltReceivedActions;
	private Dictionary<string, Action<AddLoss>> onAddUserLossActions;
	private Dictionary<string, Action<AddWin>> onAddUserWinActions;
	private Dictionary<string, Action<AddMatchesPlayed>> onAddUserMatchesPlayedActions;
	private Dictionary<string, Action<GetLoss>> onAddUserGetLossesActions;
	private Dictionary<string, Action<GetWin>> onAddUserGetWinsActions;
	private Dictionary<string, Action<SearchUser>> onSearchUserActions;
	private Dictionary<string, Action<GetMatchesPlayed>> onAddUserGetMatchesPlayedActions;

	private void OnCreateUserReceived(CreateUser createUser)
	{
		if (onUserCreatedActions.ContainsKey(createUser.Name))
		{
			onUserCreatedActions[createUser.Name].Invoke(createUser);
			onUserCreatedActions.Remove(createUser.Name);
		}
		else
		{
			Console.WriteLine("No action found for user creation with name: " + createUser.Name);
		}
		Console.WriteLine("Create user response received: " + createUser.UserWasCreated);
	}

	private void OnLoginToUserReceived(LoginToUser loginToUser)
	{
		if (onUserLoggedInActions.ContainsKey(loginToUser.Name))
		{
			onUserLoggedInActions[loginToUser.Name].Invoke(loginToUser);
			onUserLoggedInActions.Remove(loginToUser.Name);
		}
		else
		{
			Console.WriteLine("No action found for user login with name: " + loginToUser.Name);
		}
		Console.WriteLine("Login user response received: " + loginToUser.LoginWasSuccessful);
	}

	private void OnDeleteUserReceived(DeleteUser deleteUser)
	{
		if (onUserDeletedActions.ContainsKey(deleteUser.Name))
		{
			onUserDeletedActions[deleteUser.Name].Invoke(deleteUser);
			onUserDeletedActions.Remove(deleteUser.Name);
		}
		else
		{
			Console.WriteLine("No action found for user deletion with name: " + deleteUser.Name);
		}
		Console.WriteLine("Delete user response received: " + deleteUser.UserWasDeleted);
	}

	private void OnGetUserSaltReceived(GetUserSalt getUserSalt)
	{
		if (onUserSaltReceivedActions.ContainsKey(getUserSalt.Name))
		{
			onUserSaltReceivedActions[getUserSalt.Name].Invoke(getUserSalt);
			onUserSaltReceivedActions.Remove(getUserSalt.Name);
		}
		else
		{
			Console.WriteLine("No action found for getting user salt with name: " + getUserSalt.Name);
		}
		Console.WriteLine("Get user salt response received: " + getUserSalt.Salt);
	}


	private string toHexString(byte[] bytes)
	{
		string hexString = "";
		foreach (byte b in bytes)
		{
			hexString += b.ToString("X2");
		}
		return hexString;
	}

	private string generateSalt()
	{
		Random random = new Random();
		byte[] salt = new byte[16];
		random.NextBytes(salt);
		return toHexString(salt);
	}

	private string hashPassword(string password, string salt)
	{
		using (SHA256 sha256 = SHA256.Create())
		{
			byte[] saltedPassword = System.Text.Encoding.UTF8.GetBytes(password + salt);
			byte[] hash = sha256.ComputeHash(saltedPassword);
			return toHexString(hash);
		}
	}

	public void CreateUser(string name, string password, Action<CreateUser> onUserCreated)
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
		onUserCreatedActions.Add(name, onUserCreated);
		socketClient.SendDataPacket(createUser);
	}
	public void LoginToUser(string name, string password, Action<LoginToUser> onUserLoggedIn)
	{
		Console.WriteLine("Logging in user with name: " + name);
		GetUserSalt(name, (GetUserSalt getUserSalt) =>
		{
			string passwordDigest = hashPassword(password, getUserSalt.Salt);
			Console.WriteLine("Password Digest: " + passwordDigest);
			LoginToUser loginUser = new LoginToUser
			{
				Name = name,
				PasswordDigest = passwordDigest
			};
			onUserLoggedInActions.Add(name, onUserLoggedIn);
			socketClient.SendDataPacket(loginUser);
		});
	}

	public void DeleteUser(string name, string password, Action<DeleteUser> onUserDeleted)
	{
		if (name.Length < 3 || name.Length > 20)
		{
			Console.WriteLine("Username must be between 3 and 20 characters.");
			return;
		}

		if (password.Length < 6 || password.Length > 127)
		{
			Console.WriteLine("Password must be between 6 and 127 characters.");
			return;
		}
		Console.WriteLine("Deleting user with name: " + name);
		GetUserSalt(name, (GetUserSalt getUserSalt) =>
		{
			string salt = getUserSalt.Salt;
			Console.WriteLine("User salt: " + salt);
			string passwordDigest = hashPassword(password, salt);
			Console.WriteLine("Password Digest: " + passwordDigest);
			DeleteUser deleteUser = new DeleteUser
			{
				Name = name,
				PasswordDigest = passwordDigest
			};
			onUserDeletedActions.Add(name, onUserDeleted);
			socketClient.SendDataPacket(deleteUser);
		});
		;
	}

	private void GetUserSalt(string name, Action<GetUserSalt> onUserSaltReceived)
	{
		if (name.Length < 3 || name.Length > 20)
		{
			Console.WriteLine("Username must be between 3 and 20 characters.");
			return;
		}
		Console.WriteLine("Getting user salt for user with name: " + name);
		GetUserSalt getUserSalt = new GetUserSalt
		{
			Name = name
		};
		if (onUserSaltReceivedActions.ContainsKey(name))
		{
			Console.WriteLine("User salt request already in progress for user with name: " + name);
			return;
		}
		onUserSaltReceivedActions.Add(name, onUserSaltReceived);
		socketClient.SendDataPacket(getUserSalt);
	}

	private void OnAddUserWin(AddWin addWin)
	{
		if (onAddUserWinActions.ContainsKey(addWin.Name))
		{
			onAddUserWinActions[addWin.Name].Invoke(addWin);
			onAddUserWinActions.Remove(addWin.Name);
		}
		else
		{
			Console.WriteLine("No action found for user winAdd with name: " + addWin.Name);
		}
		Console.WriteLine("Get user Win response received: " + addWin.WinCount);
	}

	private void OnAddUserLoss(AddLoss addLoss)
	{
		if (onAddUserLossActions.ContainsKey(addLoss.Name))
		{
			onAddUserLossActions[addLoss.Name].Invoke(addLoss);
			onAddUserLossActions.Remove(addLoss.Name);
		}
		else
		{
			Console.WriteLine("No action found for user lossAdd with name: " + addLoss.Name);
		}
		Console.WriteLine("Get user Loss response received: " + addLoss.LossCount);
	}

	private void OnAddUserMatchesPlayed(AddMatchesPlayed addMatchesPlayed)
	{
		if (onAddUserMatchesPlayedActions.ContainsKey(addMatchesPlayed.Name))
		{
			onAddUserMatchesPlayedActions[addMatchesPlayed.Name].Invoke(addMatchesPlayed);
			onAddUserMatchesPlayedActions.Remove(addMatchesPlayed.Name);
		}
		else
		{
			Console.WriteLine("No action found for user matchAdd with name: " + addMatchesPlayed.Name);
		}
		Console.WriteLine("Get user matchcount response received: " + addMatchesPlayed.MatchesPlayedCount);
	}

	public void AddWin(string name, Action<AddWin> onAddUserWin)
	{
		Console.WriteLine("Adding a win to user with the name: " + name);
		GetUserWins(name, (GetWin winPacket) => //this but with the getloss?
		{
			//vars
			AddWin addWin = new AddWin //
			{
				Name = name,
				WinCount = winPacket.WinCount + 1
			};
			onAddUserWinActions.Add(name, onAddUserWin);
			socketClient.SendDataPacket(addWin);
		});
	}

	public void AddLoss(string name, Action<AddLoss> onAddUserLoss) //instead of int in constructor, have the function itself collect the win number, add 1 to it and put that in the datapacket
	{ //Or just have a getloss function take place before it and put the return value + 1 in constructor
		Console.WriteLine("Adding a loss to user with the name: " + name);
		GetUserLosses(name, (GetLoss lossPacket) => //this but with the getloss?
		{
			//vars
			AddLoss addLoss = new AddLoss
			{
				Name = name,
				LossCount = lossPacket.LossCount + 1
			};
			onAddUserLossActions.Add(name, onAddUserLoss);
			socketClient.SendDataPacket(addLoss);
		});
	}

	public void AddMatchesPlayed(string name, Action<AddMatchesPlayed> onAddMatchesPlayed)
	{
		Console.WriteLine("Adding a match to user with the name: " + name);
		GetUserMatchesPlayed(name, (GetMatchesPlayed matchesPlayedPacket) => //this but with the getloss?
		{
			//vars
			AddMatchesPlayed addMatchesPlayed = new AddMatchesPlayed
			{
				Name = name,
				MatchesPlayedCount = matchesPlayedPacket.MatchesPlayedCount + 1
			};
			onAddUserMatchesPlayedActions.Add(name, onAddMatchesPlayed);
			socketClient.SendDataPacket(addMatchesPlayed);
		});
	}

	public void GetUserLosses(string name, Action<GetLoss> onGetUserLoss)
	{
		if (name == "")
		{
			return;
		}
		GetLoss getLossCount = new GetLoss
		{
			Name = name,
		};
		if (!GotStatsBefore)
		{
			onAddUserGetLossesActions.Add(name, onGetUserLoss); //TODO: figure out if the add is needed
		}
		socketClient.SendDataPacket(getLossCount);
	}

	private void OnGetUserLoss(GetLoss getLoss)
	{ //TODO: figure out if the key stuff and invoke is needed
		if (onAddUserGetLossesActions.ContainsKey(getLoss.Name))
		{
			onAddUserGetLossesActions[getLoss.Name].Invoke(getLoss);
			onAddUserGetLossesActions.Remove(getLoss.Name);
		}
		else
		{
			Console.WriteLine("No action found for user lossAdd with name: " + getLoss.Name);
		}
		Console.WriteLine("Get user Loss response received: " + getLoss.LossCount);
	}

	public void GetUserWins(string name, Action<GetWin> onGetUserWin)
	{
		if (name == "")
		{
			return;
		}
		GetWin getWinCount = new GetWin
		{
			Name = name,
		};
		if (!GotStatsBefore)
		{
			onAddUserGetWinsActions.Add(getWinCount.Name, onGetUserWin);
			GotStatsBefore = true;
		}
		Console.Write("ADDEDDDDDD");
		socketClient.SendDataPacket(getWinCount);
	}

	private void OnGetUserWin(GetWin getWin)
	{
		if (onAddUserGetWinsActions.ContainsKey(getWin.Name))
		{
			onAddUserGetWinsActions[getWin.Name].Invoke(getWin);
			onAddUserGetWinsActions.Remove(getWin.Name);
			Console.Write("REMOVEDDDDDDDDDDD");
		}
		else
		{
			Console.WriteLine("No action found for user lossAdd with name: " + getWin.Name);
		}
		Console.WriteLine("Get user Loss response received: " + getWin.WinCount);
	}

	public void GetUserMatchesPlayed(string name, Action<GetMatchesPlayed> onGetUserMatchesPlayed)
	{
		if (name == "")
		{
			return;
		}
		GetMatchesPlayed getMatchCount = new GetMatchesPlayed
		{
			Name = name,
		};
		if (!GotStatsBefore)
		{
			onAddUserGetMatchesPlayedActions.Add(name, onGetUserMatchesPlayed);
		}
		socketClient.SendDataPacket(getMatchCount);
	}

	private void OnGetUserMatchesPlayed(GetMatchesPlayed getMatchesPlayed)
	{
		if (onAddUserGetMatchesPlayedActions.ContainsKey(getMatchesPlayed.Name))
		{
			onAddUserGetMatchesPlayedActions[getMatchesPlayed.Name].Invoke(getMatchesPlayed);
			onAddUserGetMatchesPlayedActions.Remove(getMatchesPlayed.Name);
		}
		else
		{
			Console.WriteLine("No action found for user lossAdd with name: " + getMatchesPlayed.Name);
		}
		Console.WriteLine("Get user Loss response received: " + getMatchesPlayed.MatchesPlayedCount);
	}

	public void SearchUser(string name, Action<SearchUser> onSearchUser)
	{
		SearchUser searchData = new SearchUser
		{
			Name = name,
		};
		Console.Write("STOPPPP ");
		//if (!DidSearchBefore)
		//{
			//DidSearchBefore = true;
			onSearchUserActions.Add(name, onSearchUser);
		//}
		socketClient.SendDataPacket(searchData);
	}

	private void OnSearchUser(SearchUser searchUser)
	{
		if (onSearchUserActions.ContainsKey(searchUser.Name))
		{
			onSearchUserActions[searchUser.Name].Invoke(searchUser);
			onSearchUserActions.Remove(searchUser.Name);
		}
		else
		{
			Console.WriteLine("No action found for user search with name: " + searchUser.Name);
		}
		Console.WriteLine("User search recieved: " + searchUser.Name);
	}
}
