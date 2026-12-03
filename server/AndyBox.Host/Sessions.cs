using System.Text.RegularExpressions;

namespace AndyBox.Host;

public record Player(Guid Id, string Name);

public class Sessions
{
    private class Session
    {
        public string? HostTokenHash;
        public readonly HashSet<string> HostConnections = [];
        public readonly Dictionary<string, Player> PlayersByTokenHash = [];
    }

    public const int MaxNameLength = 35;
    private readonly Dictionary<string, Session> _sessions = [];
    private readonly object _lock = new();

    private Session Get(string gameId)
    {
        if (!_sessions.TryGetValue(gameId, out var session)) 
        { 
            _sessions[gameId] = session = new Session(); 
        }
        return session;
    }

    // ----- Host -----

    public HostClaimResult ClaimHost(string gameId, string? hostToken, out string? newToken)
    {
        newToken = null;
        lock (_lock)
        {
            var session = Get(gameId);
            if (Tokens.Matches(hostToken, session.HostTokenHash)) 
            {
                return HostClaimResult.AlreadyHost;
            }
            if (session.HostTokenHash is not null && session.HostConnections.Count > 0)
            { 
                return HostClaimResult.TakenByAnotherScreen; 
            }

            newToken = Tokens.New();
            session.HostTokenHash = Tokens.Hash(newToken);
            return HostClaimResult.Claimed;
        }
    }

    public bool IsHost(string gameId, string? hostToken)
    {
        lock (_lock)
        {
            return Tokens.Matches(hostToken, Get(gameId).HostTokenHash);
        }
    }

    public void AddHostConnection(string gameId, string connectionId)
    {
        lock (_lock)
        {
            Get(gameId).HostConnections.Add(connectionId);
        }
    }

    public void RemoveConnection(string connectionId)
    {
        lock (_lock)
        {
            foreach (var session in _sessions.Values)
            {
                session.HostConnections.Remove(connectionId);
            }
        }
    }

    public void End(string gameId)
    {
        lock (_lock)
        {
            _sessions.Remove(gameId);
        }
    }

    // ----- Players -----

    public PlayerJoinResult TryJoin(string gameId, string rawName, int? maxPlayers, out string name, out string? playerToken)
    {
        playerToken = null;
        name = Regex.Replace(rawName ?? "", @"\s+", " ").Trim();
        if (name.Length is 0 or > MaxNameLength) 
        {
            return PlayerJoinResult.InvalidName;
        }

        lock (_lock)
        {
            var session = Get(gameId);
            if (maxPlayers is not null && session.PlayersByTokenHash.Count >= maxPlayers)
            {
                return PlayerJoinResult.GameFull;
            }

            var taken = name;
            if (IsNameTaken(session, taken))
            {
                return PlayerJoinResult.NameTaken;
            }

            playerToken = Tokens.New();
            session.PlayersByTokenHash[Tokens.Hash(playerToken)] = new Player(Guid.NewGuid(), name);
            return PlayerJoinResult.Joined;
        }
    }

    private static bool IsNameTaken(Session session, string name)
    {
        foreach (var player in session.PlayersByTokenHash.Values)
        {
            if (string.Equals(player.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    public Player? Leave(string gameId, string? playerToken)
    {
        if (playerToken is null) return null;
        lock (_lock) 
        { 
            return Get(gameId).PlayersByTokenHash.Remove(Tokens.Hash(playerToken), out var player) ? player : null; 
        }
    }

    public Player? FindPlayer(string gameId, string? playerToken)
    {
        if (playerToken is null) 
        {
            return null;
        }
        lock (_lock) 
        {
            return Get(gameId).PlayersByTokenHash.GetValueOrDefault(Tokens.Hash(playerToken));
        }
    }

    public Player[] Players(string gameId)
    {
        lock (_lock) 
        { 
            return Get(gameId).PlayersByTokenHash.Values.ToArray(); 
        }
    }

    public string[] PlayerNames(string gameId)
    {
        lock (_lock)
        {
            var names = new List<string>();
            foreach (var player in Get(gameId).PlayersByTokenHash.Values)
            {
                names.Add(player.Name);
            }

            return names.ToArray();
        }
    }
}