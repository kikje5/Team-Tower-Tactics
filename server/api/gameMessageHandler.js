const MessageHandler = require("./messageHandler.js");
class GameMessageHandler extends MessageHandler {
	constructor(io, databaseConnector, rooms) {
		super(io, databaseConnector, rooms);
	}

  handleIncomingMessages(socket) {
    this.#handleIncomingStartGameMessages(socket);
    this.#handleIncomingMoveMessages(socket);
    this.#handleIncomingAttackMessages(socket);
    this.#handleIncomingEndTurnMessages(socket);
    this.#handleIncomingGameResultMessages(socket);
    this.#handleUnitsSelectedMessages(socket);
    this.#handleIncomingTowerPlacementMessages(socket);
    this.#handleIncomingUnitPlacementMessages(socket);
    this.#handleIncomingReadyPlayerMessages(socket);
	this.#handleIncomingAbilityMessages(socket);
  }

	#handleIncomingStartGameMessages(socket) {
		socket.on("start game", async (data) => {
			//get all sockets in the room that just started.
			var sockets = await this._io.in(data.roomId).fetchSockets();

			if (sockets.length !== 2) {
				console.error("Invalid number of players in room:", data.roomId);
				return;
			}
			this._rooms[data.roomId].started = true;

			const p1Socket = sockets[0];
			const p2Socket = sockets[1];
			const p1Begins = Math.random() < 0.5;
			var startingPlayer;
			if (p1Begins) {
				startingPlayer = 1;
			} else {
				startingPlayer = 2;
			}
			console.log("starting player:", startingPlayer);
			const result = await this._databaseConnector.executePreparedQuery(
				"INSERT INTO debugroomstart(starting_player) VALUES (?)",
				[startingPlayer]
			);

			//send a message to all players that the game has started.
			//the client in the specific room can then start the game.
			//other clients can remove the game from the list of active games.
			p1Socket.emit("start my game", {roomId: data.roomId, isBeginningPlayer: p1Begins});
			p2Socket.emit("start my game", {roomId: data.roomId, isBeginningPlayer: !p1Begins});
			sockets[0].emit("start game", {roomId: data.roomId});
			sockets[1].emit("start game", {roomId: data.roomId});
		});
	}

	#handleIncomingMoveMessages(socket) {
		socket.on("move", async (data) => {
			this._io.emit("move", data);
			// var sockets = await this._io.in(data.roomId).fetchSockets();
			// sockets[0].emit("move", data);
			// sockets[1].emit("move", data);
		});
	}

	/* Old function (commented just incase we need it in the future)
  #handleIncomingAttackMessages(socket) {
        socket.on('Attack', async (data) => {
      const roomDbId = this._rooms[socket.roomId].dbid;
      await this._databaseConnector.executePreparedQuery(
        `INSERT INTO Attack(game, color, attackedUnit, attackedTower, healthAfterAttack, attackedUnitIsAlive, attackedTowerIsAlive) VALUES(?, ?, ?, ?, ?, ?, ?)`,
        [roomDbId, data.TeamColor, data.AttackedUnit, data.AttackedTower, data.HealthAfterAttack, data.AttackedUnitIsAlive, data.AttackedTowerIsAlive]);

            this._io.to(socket.roomId).emit('Attack', data);
        });
    }
        */

	#handleIncomingAttackMessages(socket) {
		socket.on("Attack", async (data) => {
			this._io.emit("Attack", data);
			// var sockets = await this._io.in(data.roomId).fetchSockets();
			// sockets[0].emit("Attack", data);
			// sockets[1].emit("Attack", data);
		});
	}

<<<<<<< server/api/gameMessageHandler.js
	#handleIncomingAbilityMessages(socket) {
		socket.on("Special", async (data) => {
			this._io.emit("Special", data);
			// var sockets = await this._io.in(data.roomId).fetchSockets();
			// sockets[0].emit("Attack", data);
			// sockets[1].emit("Attack", data);
		});
	}
=======

  #handleIncomingReadyPlayerMessages(socket) {
    socket.on("PlayerIsReady", async (data) => {
      this._io.emit("PlayerIsReady", data);
      // var sockets = await this._io.in(data.roomId).fetchSockets();
      // sockets[0].emit("Attack", data);
      // sockets[1].emit("Attack", data);
    });
  }

  #handleIncomingEndTurnMessages(socket) {
    socket.on('EndTurn', (data) => {
      console.log('EndTurn received from:', data.TeamColor);
>>>>>>> server/api/gameMessageHandler.js

	#handleIncomingEndTurnMessages(socket) {
		socket.on("EndTurn", (data) => {
			console.log("EndTurn received from:", data.TeamColor);

			this._io.to(socket.roomId).emit("EndTurn", data);
		});
	}
	#handleUnitsSelectedMessages(socket) {
		socket.on("UnitsSelected", (data) => {
			console.log("UnitsSelected received from:", data.TeamColor);

			socket.emit("UnitsSelected", data);
		});
	}

	#handleIncomingGameResultMessages(socket) {
		socket.on("GameResult", async (data) => {
			const roomDbId = this._rooms[socket.roomId].dbid;
			const winner = data.win || null;
			const draw = data.draw || false;
			const gameOver = data.gameOver || false;

			await this._databaseConnector.executePreparedQuery(
				`INSERT INTO GameResults(roomDbId, winner, draw, gameOver) VALUES(?, ?, ?, ?)`,
				[roomDbId, win, draw, gameOver]
			);

			this._io.to(socket.roomId).emit("GameResult", data);
		});
	}

	#handleIncomingTowerPlacementMessages(socket) {
		socket.on("TowerIsPlaced", (data) => {
			console.log("Tower placeing is received:", data);

			this._io.to(socket.roomId).emit("TowerIsPlaced", data);
		});
	}

	#handleIncomingUnitPlacementMessages(socket) {
		socket.on("UnitIsPlaced", (data) => {
			console.log("Unit placeing is received:", data);

			this._io.to(socket.roomId).emit("UnitIsPlaced", data);
		});
	}
}

module.exports = GameMessageHandler;
