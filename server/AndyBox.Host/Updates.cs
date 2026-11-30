using Microsoft.AspNetCore.SignalR;

namespace AndyBox.Host;

public class Updates(Sessions sessions, Games games, IHubContext<GameHub> hub)
{
    public async Task SendAsync(string gameId)
    {
        var game = games.Find(gameId);
        if (game is null) return;

        var players = sessions.Players(gameId);
        object hostView;
        List<(Guid PlayerId, object? View)> playerViews;
        lock (games.Lock)
        {
            hostView = game.GetHostView();
            playerViews = players.Select(p => (p.Id, game.GetPlayerView(p.Name))).ToList();
        }

        await hub.Clients.Group(GameHub.HostGroup(gameId)).SendAsync("HostView", hostView);
        foreach (var (playerId, view) in playerViews)
            await hub.Clients.Group(GameHub.PlayerGroup(gameId, playerId)).SendAsync("PlayerView", view);
    }
}
