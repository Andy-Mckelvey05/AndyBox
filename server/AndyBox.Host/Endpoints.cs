using Microsoft.AspNetCore.SignalR;

namespace AndyBox.Host;

public static class Endpoints
{
    public record JoinRequest(string Name);

    private static IResult Error(int status, string message)
    {
        return Results.Json(new { error = message }, statusCode: status);
    }

    public static void MapAndyBoxApi(this WebApplication app)
    {
        var api = app.MapGroup("/api");
        api.MapGet("/lan-address", GetLanAddress);
        api.MapPost("/games/{gameId}/host", ClaimHost);
        api.MapDelete("/games/{gameId}/host", EndHost);
        api.MapPost("/games/{gameId}/players", JoinPlayer);
        api.MapGet("/games/{gameId}/players/me", GetCurrentPlayer);
        api.MapDelete("/games/{gameId}/players/me", LeaveGame);
    }

    private static IResult GetLanAddress()
    {
        var address = LanAddress.Find();
        return Results.Ok(new { address = address });
    }

    private static IResult ClaimHost(string gameId, HttpRequest req, HttpResponse res, Sessions sessions, Games games)
    {
        if (games.Find(gameId) is null)
        {
            return Error(404, $"Unknown game \"{gameId}\".");
        }

        var hostToken = Cookies.Read(req, Cookies.HostName(gameId));
        var result = sessions.ClaimHost(gameId, hostToken, out var newToken);

        if (result == HostClaimResult.TakenByAnotherScreen)
        {
            return Error(409, "Another screen is already hosting this game.");
        }

        if (newToken is not null)
        {
            Cookies.Set(res, Cookies.HostName(gameId), newToken);
        }

        return Results.Ok();
    }

    private static async Task<IResult> EndHost(string gameId, HttpRequest req, HttpResponse res, Sessions sessions, Games games, IHubContext<GameHub> hub)
    {
        var game = games.Find(gameId);
        if (game is null)
        {
            return Error(404, $"Unknown game \"{gameId}\".");
        }

        var hostToken = Cookies.Read(req, Cookies.HostName(gameId));
        if (!sessions.IsHost(gameId, hostToken))
        {
            return Error(401, "This screen isn't hosting this game.");
        }

        sessions.End(gameId);

        lock (games.Lock)
        {
            game.Reset();
        }

        Cookies.Delete(res, Cookies.HostName(gameId));

        await hub.Clients.Group(GameHub.PlayerGroup(gameId)).SendAsync("SessionEnded");
        return Results.Ok();
    }

    private static async Task<IResult> JoinPlayer(string gameId, JoinRequest body, HttpResponse res, Sessions sessions, Games games, Updates updates)
    {
        var game = games.Find(gameId);
        if (game is null)
        {
            return Error(404, $"Unknown game \"{gameId}\".");
        }

        var result = sessions.TryJoin(gameId, body.Name, game.MaxPlayers, out var name, out var token);

        if (result == PlayerJoinResult.InvalidName)
        {
            return Error(400, $"Names must be 1–{Sessions.MaxNameLength} characters.");
        }

        if (result == PlayerJoinResult.NameTaken)
        {
            return Error(409, $"Someone is already called {name}.");
        }

        if (result == PlayerJoinResult.GameFull)
        {
            var response = new { error = $"This game has a max of {game.MaxPlayers} players.", maxPlayers = game.MaxPlayers };
            return Results.Json(response, statusCode: 409);
        }

        Cookies.Set(res, Cookies.PlayerName(gameId), token!);

        lock (games.Lock)
        {
            game.PlayerJoined(name);
        }

        await updates.SendPlayersAsync(gameId);
        await updates.SendAsync(gameId);
        return Results.Ok();
    }

    private static IResult GetCurrentPlayer(string gameId, HttpRequest req, Sessions sessions)
    {
        var playerToken = Cookies.Read(req, Cookies.PlayerName(gameId));
        var player = sessions.FindPlayer(gameId, playerToken);

        if (player is null)
        {
            return Error(401, "You haven't joined this game.");
        }

        return Results.Ok(new { name = player.Name });
    }

    private static async Task<IResult> LeaveGame(string gameId, HttpRequest req, HttpResponse res, Sessions sessions, Games games, Updates updates)
    {
        var playerToken = Cookies.Read(req, Cookies.PlayerName(gameId));
        var player = sessions.Leave(gameId, playerToken);

        if (player is null)
        {
            return Error(401, "You haven't joined this game.");
        }

        Cookies.Delete(res, Cookies.PlayerName(gameId));

        var game = games.Find(gameId);
        if (game is not null)
        {
            lock (games.Lock)
            {
                game.PlayerLeft(player.Name);
            }
        }

        await updates.SendPlayersAsync(gameId);
        await updates.SendAsync(gameId);
        return Results.Ok();
    }
}