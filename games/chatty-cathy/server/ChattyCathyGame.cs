using System.Text.Json;
using AndyBox.Sdk;

namespace ChattyCathy.Server;

public record ChatMessage(string Name, string Text, string Colour);

public class ChattyCathyGame : IGame
{
    private const int MaxMessageLength = 200;
    private const int MaxMessages = 20;

    private static readonly string[] Colours =
    [
        "#c62828", // red
        "#2e7d32", // green
        "#1565c0", // blue
        "#6a1b9a", // purple
        "#ad1457", // pink
        "#00796b", // teal
        "#bf360c", // orange
        "#6d4c41", // brown
        "#827717", // olive
        "#0000ee", // classic link blue
    ];

    private readonly List<ChatMessage> _messages = [];
    private readonly Dictionary<string, string> _playerColours = [];
    private int _total;

    public string Id => "chatty-cathy";

    public void PlayerJoined(string playerName)
    {
        var fewestUsers = Colours.Min(c => _playerColours.Values.Count(used => used == c));
        var choices = Colours.Where(c => _playerColours.Values.Count(used => used == c) == fewestUsers).ToArray();
        _playerColours[playerName] = choices[Random.Shared.Next(choices.Length)];
    }

    public void PlayerLeft(string playerName) => _playerColours.Remove(playerName);

    public void HandleAction(string playerName, string type, JsonElement payload)
    {
        if (type != "send-message") return;

        var text = payload.ValueKind == JsonValueKind.Object && payload.TryGetProperty("text", out var value)
            ? value.GetString()?.Trim()
            : null;
        if (string.IsNullOrEmpty(text)) return;
        if (text.Length > MaxMessageLength) text = text[..MaxMessageLength];

        _messages.Add(new ChatMessage(playerName, text, _playerColours.GetValueOrDefault(playerName, "#000000")));
        _total++;
        if (_messages.Count > MaxMessages) _messages.RemoveAt(0);
    }

    public object GetHostView() => new { messages = _messages.ToArray(), total = _total };

    public void Reset()
    {
        _messages.Clear();
        _playerColours.Clear();
        _total = 0;
    }
}