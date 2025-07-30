// TODO: Use injection instead of singleton pattern.

namespace Exercises.SingletonProblems
{
	using System;
	using System.Collections.Generic;
	using System.Collections.ObjectModel;
	using System.Linq;
	using Exercises.Dependencies;

	public class Player
    {
        public string Name { get; set; }
    }

    public interface IPlayerManager
    {
        IList<Player> Players { get; }
        void AddPlayer(Player player);
        void RemovePlayer(Player player);
    }

    public class PlayerManager : IPlayerManager
    {
        private IList<Player> _players;

        public IList<Player> Players { get; private set; }

        public PlayerManager()
        {
            _players = new List<Player>();
            Players = new ReadOnlyCollection<Player>(_players);
        }

        public void AddPlayer(Player player)
        {
            if(_players.Contains(player))
                throw new ArgumentException("player");

            _players.Add(player);
        }
        
        public void RemovePlayer(Player player)
        {
            if (!_players.Contains(player))
                throw new ArgumentException("player");

            _players.Remove(player);
        }
    }

    public class Lobby
    {
        private readonly Tchat _tchat;
        private readonly IPlayerManager _playerManager;

        public Lobby(Tchat tchat, IPlayerManager playerManager)
        {
            _tchat = tchat;
            _playerManager = playerManager;
        }

        public void Join(Player player)
        {
            _playerManager.AddPlayer(player);
            _tchat.Broadcast(player.Name + " has joined the lobby.");
        }
    }

    public class Game
    {
        private readonly Tchat _tchat;
        private readonly IPlayerManager _playerManager;

        public Game(Tchat tchat, IPlayerManager playerManager)
        {
            _tchat = tchat;
            _playerManager = playerManager;
        }

        public void Close()
        {
            var players = _playerManager.Players.ToArray();
            foreach(var p in players)
                _playerManager.RemovePlayer(p);

            _tchat.Broadcast("Game closed.");
        }
    }

    public class E1
    {
        public static void Init(Tchat tchat)
        {
            var playerManager = new PlayerManager();
            var lobby = new Lobby(tchat, playerManager);
            var game = new Game(tchat, playerManager);

            var players = new[]
            {
                new Player() {Name = "John"},
                new Player() {Name = "Bob"},
                new Player() {Name = "Albert"},
            };

            foreach(var p in players)
                lobby.Join(p);

            game.Close();
        }
    }
}
