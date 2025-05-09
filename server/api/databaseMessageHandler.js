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
	}

	#handleIncomingCreateUserMessages(socket) {
		socket.on("create user", async (data) => {
			var username = data.name;
			var passwordDigest = data.passwordDigest;
			var salt = data.salt;

			console.log("username: " + username);
			console.log("passwordDigest: " + passwordDigest);
			console.log("salt: " + salt);
			try {
				var result = await this._databaseConnector.executePreparedQuery(
					"INSERT INTO `users`(`name`, `password`, `salt`) VALUES (?, ?, ?)",
					[username, passwordDigest, salt]
				);
				var affectedRows = result.rows.affectedRows;
				console.log("Created User with username: " + username);
				console.log(affectedRows > 0);
				socket.emit("create user", {
					name: username,
					passwordDigest: passwordDigest,
					salt: salt,
					userWasCreated: result.affectedRows > 0,
				});
			} catch (err) {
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
			var username = data.name;
			var passwordDigest = data.passwordDigest;
			if (!this.#tryLoginToUser(username, passwordDigest)) {
				console.log("tried to delete user but couldn't login");
				socket.emit("delete user", {
					name: username,
					passwordDigest: passwordDigest,
					userWasDeleted: false,
				});
				return;
			}
			try {
				var result = await this._databaseConnector.executePreparedQuery(
					"DELETE FROM `users` WHERE `name` = ?",
					[username]
				);
				var affectedRows = result.rows.affectedRows;
				console.log("Deleted User with username: " + username);
				console.log(affectedRows > 0);
				socket.emit("delete user", {
					name: username,
					passwordDigest: passwordDigest,
					userWasDeleted: affectedRows > 0,
				});
			} catch (err) {
				console.log(err);
				console.log("failed to delete user with username: " + username);
				socket.emit("delete user", {name: username, passwordDigest: passwordDigest, userWasDeleted: false});
			}
		});
	}

	#handleIncomingLoginToUserMessages(socket) {
		socket.on("login to user", async (data) => {
			console.log("logging in to user with name: " + data.name);
			var username = data.name;
			var passwordDigest = data.passwordDigest;
			var result = await this.#tryLoginToUser(username, passwordDigest);
			console.log(result);
			socket.emit("login to user", {name: username, passwordDigest: passwordDigest, loginWasSuccessful: result});
		});
	}

	async #tryLoginToUser(username, passwordDigest) {
		var result = await this._databaseConnector.executePreparedQuery(
			"SELECT * FROM `users` WHERE `name` = ? AND `password` = ?",
			[username, passwordDigest]
		);
		return result.rows.length > 0;
	}

	#handleIncomingGetUserSaltMessages(socket) {
		socket.on("get user salt", async (data) => {
			var username = data.name;
			try {
				var result = await this._databaseConnector.executePreparedQuery(
					"SELECT `salt` FROM `users` WHERE `name` = ?",
					[username]
				);
				var salt = result.rows[0].salt;
				console.log("got salt for user: " + username);
				console.log(salt);
				socket.emit("get user salt", {name: username, salt: salt});
			} catch (err) {
				console.log("failed to get salt for user: " + username);
				socket.emit("get user salt", {name: username, salt: 0});
			}
		});
	}
}

module.exports = DatabaseMessageHandler;
