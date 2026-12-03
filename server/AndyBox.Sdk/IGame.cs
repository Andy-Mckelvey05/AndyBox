using System.Text.Json;

namespace AndyBox.Sdk;

public interface IGame
{
    string Id { get; }

    void HandleAction(string playerName, string type, JsonElement payload);

    object GetHostView();

    void Reset();

    object? GetPlayerView(string playerName)
    {
        return null;
    }

    int? MaxPlayers
    {
        get
        {
            return null;
        }
    }

    void HandleHostAction(string type, JsonElement payload) { }

    void PlayerJoined(string playerName) { }

    void PlayerLeft(string playerName) { }
}