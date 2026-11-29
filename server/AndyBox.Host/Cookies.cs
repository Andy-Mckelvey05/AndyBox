namespace AndyBox.Host;

public static class Cookies
{
    public static string HostName(string gameId) => $"andybox_host_{gameId}";
    public static string PlayerName(string gameId) => $"andybox_player_{gameId}";

    private static CookieOptions Options() => new()
    {
        HttpOnly = true,
        SameSite = SameSiteMode.Strict,
        Expires = DateTimeOffset.UtcNow.AddDays(1),
        IsEssential = true,
    };

    public static void Set(HttpResponse response, string name, string token) =>
        response.Cookies.Append(name, token, Options());

    public static void Delete(HttpResponse response, string name) =>
        response.Cookies.Delete(name, Options());

    public static string? Read(HttpRequest? request, string name) =>
        request?.Cookies.TryGetValue(name, out var value) == true ? value : null;
}
