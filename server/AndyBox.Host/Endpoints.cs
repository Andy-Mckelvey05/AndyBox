using Microsoft.AspNetCore.SignalR;

namespace AndyBox.Host;

public static class Endpoints
{
    public record JoinRequest(string Name);

    private static IResult Error(int status, string message) => Results.Json(new { error = message }, statusCode: status);

    public static void MapAndyBoxApi(this WebApplication app)
    {
        var api = app.MapGroup("/api");

        api.MapGet("/lan-address", () => new { address = LanAddress.Find() });

        api.MapPost("/games/{gameId}/host", (string gameId, HttpRequest req, HttpResponse res, Sessions sessions, Games games) =>
        {
            if (games.Find(gameId) is null) return Error(404, $"Unknown game \"{gameId}\".");

            var result = sessions.ClaimHost(gameId, Cookies.Read(req, Cookies.HostName(gameId)), out var newToken);
            if (result == Sessions.ClaimResult.TakenByAnotherScreen)
                return Error(409, "Another screen is already hosting this game.");

            if (newToken is not null) Cookies.Set(res, Cookies.HostName(gameId), newToken);
            return Results.Ok();
        });

        api.MapDelete("/games/{gameId}/host", async (string gameId, HttpRequest req, HttpResponse res,
            Sessions sessions, Games games, IHubContext<GameHub> hub) =>
        {
            var game = games.Find(gameId);
            if (game is null) return Error(404, $"Unknown game \"{gameId}\".");
            if (!sessions.IsHost(gameId, Cookies.Read(req, Cookies.HostName(gameId))))
                return Error(401, "This screen isn't hosting this game.");

            sessions.End(gameId);
            lock (games.Lock) game.Reset();
            Cookies.Delete(res, Cookies.HostName(gameId));

            await hub.Clients.Group(GameHub.PlayerGroup(gameId)).SendAsync("SessionEnded");
            return Results.Ok();
        });

        api.MapPost("/games/{gameId}/players", async (string gameId, JoinRequest body, HttpResponse res,
            Sessions sessions, Games games, IHubContext<GameHub> hub, Updates updates) =>
        {
            var game = games.Find(gameId);
            if (game is null) return Error(404, $"Unknown game \"{gameId}\".");

            switch (sessions.TryJoin(gameId, body.Name, out var name, out var token))
            {
                case Sessions.JoinResult.InvalidName: return Error(400, $"Names must be 1–{Sessions.MaxNameLength} characters.");
                case Sessions.JoinResult.NameTaken: return Error(409, $"Someone is already called {name}.");
            }

            Cookies.Set(res, Cookies.PlayerName(gameId), token!);
            lock (games.Lock) game.PlayerJoined(name);
            await hub.Clients.Group(GameHub.HostGroup(gameId)).SendAsync("Players", sessions.PlayerNames(gameId));
            await updates.SendAsync(gameId);
            return Results.Ok();
        });

        api.MapGet("/games/{gameId}/players/me", (string gameId, HttpRequest req, Sessions sessions) =>
        {
            var player = sessions.FindPlayer(gameId, Cookies.Read(req, Cookies.PlayerName(gameId)));
            return player is null ? Error(401, "You haven't joined this game.") : Results.Ok(new { name = player.Name });
        });

        api.MapDelete("/games/{gameId}/players/me", async (string gameId, HttpRequest req, HttpResponse res,
            Sessions sessions, Games games, IHubContext<GameHub> hub, Updates updates) =>
        {
            var player = sessions.Leave(gameId, Cookies.Read(req, Cookies.PlayerName(gameId)));
            if (player is null) return Error(401, "You haven't joined this game.");

            Cookies.Delete(res, Cookies.PlayerName(gameId));
            var game = games.Find(gameId);
            if (game is not null) lock (games.Lock) game.PlayerLeft(player.Name);
            await hub.Clients.Group(GameHub.HostGroup(gameId)).SendAsync("Players", sessions.PlayerNames(gameId));
            await updates.SendAsync(gameId);
            return Results.Ok();
        });
    }
}