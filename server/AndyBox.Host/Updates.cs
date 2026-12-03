using Microsoft.AspNetCore.SignalR;

namespace AndyBox.Host;

public class Updates(Sessions sessions, Games games, IHubContext<GameHub> hub)
{
    public async Task SendPlayersAsync(string gameId)
    {
        var game = games.Find(gameId);
        if (game is null)
        {
            return;
        }

        var names = sessions.PlayerNames(gameId);
        await hub.Clients.Group(GameHub.HostGroup(gameId)).SendAsync("Players", names, game.MaxPlayers);
    }

    public async Task SendAsync(string gameId)
    {
        var game = games.Find(gameId);
        if (game is null) 
        { 
            return; 
        }

        var players = sessions.Players(gameId);
        object hostView;
        List<(Guid PlayerId, object? View)> playerViews;

        lock (games.Lock)
        {
            hostView = game.GetHostView();

            playerViews = new List<(Guid PlayerId, object? View)>();
            foreach (var player in players)
            {
                var view = game.GetPlayerView(player.Name);
                playerViews.Add((player.Id, view));
            }
        }

        await hub.Clients.Group(GameHub.HostGroup(gameId)).SendAsync("HostView", hostView);
        foreach (var (playerId, view) in playerViews)
        {
            await hub.Clients.Group(GameHub.PlayerGroup(gameId, playerId)).SendAsync("PlayerView", view);
        }
            
    }
}
