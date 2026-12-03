using System.Text.Json;
using Microsoft.AspNetCore.SignalR;

namespace AndyBox.Host;

public class GameHub(Sessions sessions, Games games, Updates updates) : Hub
{
    public static string HostGroup(string gameId)
    {
        return $"host:{gameId}";
    }

    public static string PlayerGroup(string gameId)
    {
        return $"players:{gameId}";
    }

    public static string PlayerGroup(string gameId, Guid playerId)
    {
        return $"player:{gameId}:{playerId}";
    }

    private HttpRequest? Request
    {
        get 
        { 
            return Context.GetHttpContext()?.Request; 
        }
    }

    // ----- Host -----

    public async Task WatchAsHost(string gameId)
    {
        var game = games.Find(gameId) ?? throw new HubException($"Unknown game \"{gameId}\".");

        if (!sessions.IsHost(gameId, Cookies.Read(Request, Cookies.HostName(gameId))))
        {
            throw new HubException("This screen isn't hosting this game.");
        }

        sessions.AddHostConnection(gameId, Context.ConnectionId);
        await Groups.AddToGroupAsync(Context.ConnectionId, HostGroup(gameId));

        object view;
        lock (games.Lock) view = game.GetHostView();
        await Clients.Caller.SendAsync("Players", sessions.PlayerNames(gameId), game.MaxPlayers);
        await Clients.Caller.SendAsync("HostView", view);
    }

    public async Task HostAction(string gameId, string type, JsonElement payload)
    {
        var game = games.Find(gameId) ?? throw new HubException($"Unknown game \"{gameId}\".");

        if (!sessions.IsHost(gameId, Cookies.Read(Request, Cookies.HostName(gameId))))
        {
            throw new HubException("This screen isn't hosting this game.");
        }

        lock (games.Lock)
        {
            game.HandleHostAction(type, payload);
        }

        await updates.SendAsync(gameId);
    }

    // ----- Players -----

    public async Task WatchAsPlayer(string gameId)
    {
        var game = games.Find(gameId) ?? throw new HubException($"Unknown game \"{gameId}\".");
        var player = sessions.FindPlayer(gameId, Cookies.Read(Request, Cookies.PlayerName(gameId))) ?? throw new HubException("Join the game first.");

        await Groups.AddToGroupAsync(Context.ConnectionId, PlayerGroup(gameId));
        await Groups.AddToGroupAsync(Context.ConnectionId, PlayerGroup(gameId, player.Id));

        object? view;
        lock (games.Lock) view = game.GetPlayerView(player.Name);
        await Clients.Caller.SendAsync("PlayerView", view);
    }

    public async Task SendAction(string gameId, string type, JsonElement payload)
    {
        var game = games.Find(gameId) ?? throw new HubException($"Unknown game \"{gameId}\".");
        var player = sessions.FindPlayer(gameId, Cookies.Read(Request, Cookies.PlayerName(gameId))) ?? throw new HubException("Join the game first.");

        lock (games.Lock) game.HandleAction(player.Name, type, payload);
        await updates.SendAsync(gameId);
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        sessions.RemoveConnection(Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }
}
