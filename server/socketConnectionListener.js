const MySqlDatabase = require("./framework/utils/mySqlDatabase");
const GameMessageHandler = require("./api/gameMessageHandler");
const RoomMessageHandler = require("./api/roomMessageHandler");
const DatabaseMessageHandler = require("./api/databaseMessageHandler");

class SocketConnectionListener {
	#databaseConnector;
	#roomMessageHandler;
	#gameMessageHandler;
	#databaseMessageHandler;

	#io = null;
	#rooms = {};
	#cryptoHelper = require("./framework/utils/cryptoHelper");
	#sessionStore = require("./framework/utils/sessionStore");

  #io = null;
  #rooms = {};
  #cryptoHelper = require("./framework/utils/cryptoHelper");
  #sessionStore = require("./framework/utils/sessionStore");

	initializeServer(server) {
		this.#databaseConnector = new MySqlDatabase();
		this.#io = require("socket.io")(server);

		this.#roomMessageHandler = new RoomMessageHandler(this.#io, this, this.#rooms);
		this.#gameMessageHandler = new GameMessageHandler(this.#io, this, this.#rooms);
		this.#databaseMessageHandler = new DatabaseMessageHandler(this.#io, this, this.#rooms);

  initializeServer(server) {
    this.#databaseConnector = new MySqlDatabase();
    this.#io = require("socket.io")(server);

	executePreparedQuery(query, parameters) {
		return this.#databaseConnector.executePreparedQuery(query, parameters);
	}

    this.#handleSocketSession();
    this.#handleIncomingConnections(this.#io);
  }

  executePreparedQuery(query, parameters) {
    return this.#databaseConnector.executePreparedQuery(query, parameters);
  }

			//if the session is found, then the user is reconnected.
			if (session) {
				//restore the session id and user id on the socket.
				socket.sessionId = sessionId;
				socket.userId = session.userId;

				//if the session contains a room id, then the user was in a room before the connection was lost.
				if (session.roomId) {
					//restore the room id and player name on the socket.
					socket.roomId = session.roomId;
					socket.playerName = session.playerName;

      //if the session id is present, find the session in the session store.
      const session = this.#sessionStore.findSession(sessionId);

      //if the session is found, then the user is reconnected.
      if (session) {
        //restore the session id and user id on the socket.
        socket.sessionId = sessionId;
        socket.userId = session.userId;

					console.log(socket.sessionId, "restored in room", session.roomId);
				} else {
					console.log(socket.sessionId, "restored");
				}
			} else {
				//If the session id is not present, create a new one.
				socket.sessionId = this.#getRandomId();
				socket.userId = this.#getRandomId();

				console.log(socket.sessionId, "connected");
			}
			socket.emit("session established", {sessionId: socket.sessionId, userId: socket.userId});
			return next();
		});
	}

	async #handleIncomingConnections() {
		this.#io.on("connection", (socket) => {
			//make sure that this socket can receive id based messages by entering the room.
			socket.join(socket.userId);
			this.#storeSession(socket);
			this.#handleDisconnect(socket);

			this.#roomMessageHandler.handleIncomingMessages(socket);
			this.#gameMessageHandler.handleIncomingMessages(socket);
			this.#databaseMessageHandler.handleIncomingMessages(socket);

			socket.emit("session established", {
				sessionId: socket.sessionId,
				userId: socket.userId,
			});
		});
	}

        console.log(socket.sessionId, "connected");
      }
      socket.emit("session established", {sessionId: socket.sessionId, userId: socket.userId});
      return next();
    });
  }

  async #handleIncomingConnections() {
    this.#io.on("connection", (socket) => {
      //make sure that this socket can receive id based messages by entering the room.
      socket.join(socket.userId);
      this.#storeSession(socket);
      this.#handleDisconnect(socket);

	#handleDisconnect(socket) {
		socket.on("disconnect", async () => {
			//first emit a message to all players in the room that the player has disconnected.
			this.#emitPlayerStateChangeToAllPlayersInRoom(socket, "player disconnected");

      socket.emit("session established", {
        sessionId: socket.sessionId,
        userId: socket.userId,
      });
    });
  }

  #leaveRoomAfterDisconnect(socket, timer) {
    setTimeout(() => {
      //check if the socket is still disconnected.
      if (!socket.connected) {
        //leave the room.
        this.#roomMessageHandler.leaveRoom(socket);
      }
    }, timer);
  }

	#storeSession(socket) {
		this.#sessionStore.saveSession(socket.sessionId, {
			userId: socket.userId,
			roomId: socket.roomId,
			playerName: socket.playerName,
		});
	}
}

module.exports = SocketConnectionListener;
