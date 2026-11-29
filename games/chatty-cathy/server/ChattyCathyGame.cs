using System.Text.Json;
using AndyBox.Sdk;

namespace ChattyCathy.Server;

public record ChatMessage(string Name, string Text);

public class ChattyCathyGame : IGame
{
    private const int MaxMessageLength = 200;
    private const int MaxMessages = 20;
    private readonly List<ChatMessage> _messages = [];
    private int _total;

    public string Id => "chatty-cathy";

    public void HandleAction(string playerName, string type, JsonElement payload)
    {
        if (type != "send-message") return;

        var text = payload.ValueKind == JsonValueKind.Object && payload.TryGetProperty("text", out var value)
            ? value.GetString()?.Trim()
            : null;
        if (string.IsNullOrEmpty(text)) return;
        if (text.Length > MaxMessageLength) text = text[..MaxMessageLength];

        _messages.Add(new ChatMessage(playerName, text));
        _total++;
        if (_messages.Count > MaxMessages) _messages.RemoveAt(0);
    }

    public object GetHostView() => new { messages = _messages.ToArray(), total = _total };

    public void Reset()
    {
        _messages.Clear();
        _total = 0;
    }
}