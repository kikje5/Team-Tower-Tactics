const MessageHandler = require("./messageHandler.js");
class DatabaseMessageHandler extends MessageHandler {
	constructor(io, databaseConnector, rooms) {
		super(io, databaseConnector, rooms);
	}

	handleIncomingMessages(socket) {
		this.#handleIncomingCreateUserMessages(socket);
		this.#handleIncomingDeleteUserMessages(socket);
		this.#handleIncomingLoginToUserMessages(socket);
		this.#handleIncomingGetUserSaltMessages(socket);
		this.#handleIncomingAddUserLoseMessages(socket);
		this.#handleIncomingGetUserLoseMessages(socket);
		this.#handleIncomingAddUserWinMessages(socket);
		this.#handleIncomingGetUserWinMessages(socket);
		this.#handleIncomingAddUserMatchesPlayedMessages(socket);
		this.#handleIncomingGetUserMatchesPlayedMessages(socket);
		this.#handleIncomingSearchUserMessages(socket);
	}

	#handleIncomingCreateUserMessages(socket) {
		socket.on("create user", async (data) => {
			//get all DataPacket data to local variables
			var username = data.name;
			var passwordDigest = data.passwordDigest;
			var salt = data.salt;

			//log received data for debugging purposes/understanding what is happening
			console.log("username: " + username);
			console.log("passwordDigest: " + passwordDigest);
			console.log("salt: " + salt);

			//this is in a try catch block to catch errors when the query is invalid (such as when the username already exists)
			try {
				var result = await this._databaseConnector.executePreparedQuery(
					"INSERT INTO `users`(`name`, `password`, `salt`) VALUES (?, ?, ?)",
					[username, passwordDigest, salt]
				);
				//if the affected rows is 0, then the user was not created if it is 1, then the user was created
				var affectedRows = result.rows.affectedRows;
				if (affectedRows == 0) {
					//log that the user was not created and send back the response
					console.log("Failed to create user with username: " + username);
					socket.emit("create user", {
						name: username,
						passwordDigest: passwordDigest,
						salt: salt,
						userWasCreated: false,
					});
					return;
				}
				//the affected rows is not 0, so the user was created
				console.log("Created User with username: " + username);
				socket.emit("create user", {
					name: username,
					passwordDigest: passwordDigest,
					salt: salt,
					userWasCreated: true,
				});
			} catch (err) {
				//the query was invalid so the user was not created
				console.log(err);
				console.log("failed to create user with username: " + username);
				socket.emit("create user", {
					name: username,
					passwordDigest: passwordDigest,
					salt: salt,
					userWasCreated: false,
				});
			}
		});
	}

	#handleIncomingDeleteUserMessages(socket) {
		socket.on("delete user", async (data) => {
			//get all DataPacket data to local variables
			var username = data.name;
			var passwordDigest = data.passwordDigest;
			console.log("trying to delete user with username: " + username);

			//you may only delete an account if you can login to it
			if (!this.#tryLoginToUser(username, passwordDigest)) {
				//you could not login to the account
				console.log("tried to delete user but couldn't login");
				socket.emit("delete user", {
					name: username,
					passwordDigest: passwordDigest,
					userWasDeleted: false,
				});
				return;
			}

			//this is in a try catch block to catch errors when the query is invalid
			try {
				var result = await this._databaseConnector.executePreparedQuery(
					"DELETE FROM `users` WHERE `name` = ?",
					[username]
				);
				//if the affected rows is 0, then the user was not deleted if it is 1, then the user was deleted
				var affectedRows = result.rows.affectedRows;
				if (affectedRows == 0) {
					//log that the user was not deleted and send back the response
					console.log("Failed to delete user with username: " + username);
					socket.emit("delete user", {
						name: username,
						passwordDigest: passwordDigest,
						userWasDeleted: false,
					});
					return;
				}
				//the affected rows is not 0, so the user was deleted
				console.log("Deleted User with username: " + username);
				socket.emit("delete user", {
					name: username,
					passwordDigest: passwordDigest,
					userWasDeleted: affectedRows > 0,
				});
			} catch (err) {
				//the query was invalid so the user was not deleted
				console.log(err);
				console.log("failed to delete user with username: " + username);
				socket.emit("delete user", {name: username, passwordDigest: passwordDigest, userWasDeleted: false});
			}
		});
	}

	#handleIncomingLoginToUserMessages(socket) {
		socket.on("login to user", async (data) => {
			//get all DataPacket data to local variables
			var username = data.name;
			var passwordDigest = data.passwordDigest;
			console.log("logging in to user with name: " + username);

			//you can only login to an account if you can login to it
			var result = await this.#tryLoginToUser(username, passwordDigest);
			if (!result) {
				//you could not login to the account
				console.log("tried to login to user but couldn't login");
				socket.emit("login to user", {
					name: username,
					passwordDigest: passwordDigest,
					loginWasSuccessful: false,
				});
				return;
			}
			console.log("logged in to user with name: " + username);
			socket.emit("login to user", {name: username, passwordDigest: passwordDigest, loginWasSuccessful: true});
		});
	}

	async #tryLoginToUser(username, passwordDigest) {
		//this is not in a try catch block because when the query goes wrong it will just return 0 rows, it is a SELECT query
		var result = await this._databaseConnector.executePreparedQuery( //
			"SELECT * FROM `users` WHERE `name` = ? AND `password` = ?",
			[username, passwordDigest]
		);
		//if it returns 0 rows, then the user with that password does not exist
		//if it returns 1 row, then the user with that password exists
		return result.rows.length > 0;
	}

	async #trySearchUser(username) {
		var result = await this._databaseConnector.executePreparedQuery(
			"SELECT `name` FROM `users` WHERE `name` = ?",
			[username]
		);
		return result.rows[0].name != null;
	}

	#handleIncomingGetUserSaltMessages(socket) {
		socket.on("get user salt", async (data) => {
			//get all DataPacket data to local variables
			var username = data.name;
			console.log("getting salt for user: " + username);

			//this is not in a try catch block because when the query goes wrong it will just return 0 rows, it is a SELECT query
			var result = await this._databaseConnector.executePreparedQuery(
				"SELECT `salt` FROM `users` WHERE `name` = ?",
				[username]
			);
			if (result.rows.length == 0) {
				//the user does not exist
				console.log("failed to get salt for user: " + username);
				socket.emit("get user salt", {name: username, salt: null});
				return;
			}
			var salt = result.rows[0].salt;
			console.log("got salt for user: " + username + ": " + salt);
			socket.emit("get user salt", {name: username, salt: salt});
		});
	}

	#handleIncomingAddUserLoseMessages(socket) {
		socket.on("Add Loss", async (data) => {
			var username = data.name;
			var loses = data.LossCount;
			console.log("Adding Loss number to: " + username);

			var result = await this._databaseConnector.executePreparedQuery(
				"UPDATE `users` SET `total_loses` = ? WHERE `name` = ?", //loses is placeholder idk the table name or if i did sql right
				[loses, username]
			);
		})
	}

	#handleIncomingGetUserLoseMessages(socket) {
		socket.on("Get Loss", async (data) => {
			var username = data.name;
			if(username == null)
			{
				return;
			}
			console.log("getting Loses for user: " + username)

			var result = await this._databaseConnector.executePreparedQuery(
			"SELECT `total_loses` FROM `users` WHERE `name` = ?", //loses is placeholder, idk the name in table
			[username]
		);
		var loses = result.rows[0].total_loses;
		socket.emit("Get Loss", {name: username, total_loses: loses}); //loses is placeholder idk if we need the emit
		return loses;
	})
	}

	#handleIncomingAddUserWinMessages(socket) {
		socket.on("Add Win", async (data) => {
			var username = data.name;
			var wins = data.WinCount;
			console.log("Adding win number to: " + username);

			var result = await this._databaseConnector.executePreparedQuery(
				"UPDATE `users` SET `total_wins` = ? WHERE `name` = ?", //wins is placeholder idk the table name or if i did sql right
				[wins, username]
			);
		})
	}

	#handleIncomingGetUserWinMessages(socket) {
		socket.on("Get Win", async (data) => {
			var username = data.name;
			if(username == null)
			{
				return;
			}
			console.log("getting Wins for user: " + username)

			var result = await this._databaseConnector.executePreparedQuery(
			"SELECT `total_wins` FROM `users` WHERE `name` = ?", //wins is placeholder, idk the name in table
			[username]
		);
		var wins = result.rows[0].total_wins;
		socket.emit("Get Win", {name: username, total_wins: wins}); //wins is placeholder idk if we need the emit
		return wins;
	})
	}

	#handleIncomingAddUserMatchesPlayedMessages(socket) {
		socket.on("Add Matches Played", async (data) => {
			var username = data.name;
			var matchesPlayed = data.MatchesPlayedCount;
			console.log("Adding matchesPlayed number to: " + username);

			var result = await this._databaseConnector.executePreparedQuery(
				"UPDATE `users` SET `total_played` = ? WHERE `name` = ?", //matchesPlayed is placeholder idk the table name or if i did sql right
				[matchesPlayed, username]
			);
		})
	}

	#handleIncomingGetUserMatchesPlayedMessages(socket) {
		socket.on("Get Matches Played", async (data) => {
			var username = data.name;
			if(username == null)
			{
				return;
			}
			console.log("getting Matches played for user: " + username)

			var result = await this._databaseConnector.executePreparedQuery(
			"SELECT `total_played` FROM `users` WHERE `name` = ?", //matchesPlayed is placeholder, idk the name in table
			[username]
		);
		var matchesPlayed = result.rows[0].total_played;
		socket.emit("Get Matches Played", {name: username, total_played: matchesPlayed}); //matchesPlayed is placeholder idk if we need the emit
		return matchesPlayed;
	})
	}

	#handleIncomingSearchUserMessages(socket) {
		socket.on("search for user", async (data) => {
			var username = data.name;
			console.log("Searching for user: " + username)

			var result = await this.#trySearchUser(username);
			if (!result)
			{
				console.log("user could not be searched");
				socket.emit("search for user", {
					name: username,
					SearchWasSuccessful: false,
				});
				return;
			}

			socket.emit("search for user", {
				name: username,
				SearchWasSuccessful: true,
			});
			return username;
	})
	}
}

module.exports = DatabaseMessageHandler;
