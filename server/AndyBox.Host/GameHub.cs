using System.Text.Json;
using Microsoft.AspNetCore.SignalR;

namespace AndyBox.Host;

public class GameHub(Sessions sessions, Games games) : Hub
{
    public static string HostGroup(string gameId) => $"host:{gameId}";
    public static string PlayerGroup(string gameId) => $"players:{gameId}";

    private HttpRequest? Request => Context.GetHttpContext()?.Request;

    // ----- Host -----

    public async Task WatchAsHost(string gameId)
    {
        var game = games.Find(gameId) ?? throw new HubException($"Unknown game \"{gameId}\".");
        if (!sessions.IsHost(gameId, Cookies.Read(Request, Cookies.HostName(gameId))))
            throw new HubException("This screen isn't hosting this game.");

        sessions.AddHostConnection(gameId, Context.ConnectionId);
        await Groups.AddToGroupAsync(Context.ConnectionId, HostGroup(gameId));

        object view;
        lock (games.Lock) view = game.GetHostView();
        await Clients.Caller.SendAsync("Players", sessions.PlayerNames(gameId));
        await Clients.Caller.SendAsync("HostView", view);
    }

    // ----- Players -----

    public async Task WatchAsPlayer(string gameId)
    {
        if (games.Find(gameId) is null) throw new HubException($"Unknown game \"{gameId}\".");
        if (sessions.FindPlayer(gameId, Cookies.Read(Request, Cookies.PlayerName(gameId))) is null)
            throw new HubException("Join the game first.");

        await Groups.AddToGroupAsync(Context.ConnectionId, PlayerGroup(gameId));
    }

    public async Task SendAction(string gameId, string type, JsonElement payload)
    {
        var game = games.Find(gameId) ?? throw new HubException($"Unknown game \"{gameId}\".");
        var player = sessions.FindPlayer(gameId, Cookies.Read(Request, Cookies.PlayerName(gameId)))
            ?? throw new HubException("Join the game first.");

        object view;
        lock (games.Lock)
        {
            game.HandleAction(player.Name, type, payload);
            view = game.GetHostView();
        }

        await Clients.Group(HostGroup(gameId)).SendAsync("HostView", view);
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        sessions.RemoveConnection(Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }
}
