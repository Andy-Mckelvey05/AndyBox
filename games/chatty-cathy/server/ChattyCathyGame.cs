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
        "#e03c09", // orange
        "#2e7d32", // green
        "#00796b", // teal
        "#1565c0", // blue
        "#0000ee", // royal blue
        "#6a1b9a", // purple
        "#ad1457", // pink
    ];

    private readonly List<ChatMessage> _messages = [];
    private readonly Dictionary<string, string> _playerColours = [];
    private int _total;

    public string Id
    {
        get { return "chatty-cathy"; }
    }

    public void PlayerJoined(string playerName)
    {
        var fewestUsers = int.MaxValue;
        foreach (var colour in Colours)
        {
            var users = CountPlayersUsing(colour);
            if (users < fewestUsers)
            {
                fewestUsers = users;
            }
        }


        var choices = new List<string>();
        foreach (var colour in Colours)
        {
            if (CountPlayersUsing(colour) == fewestUsers)
            {
                choices.Add(colour);
            }
        }

        _playerColours[playerName] = choices[Random.Shared.Next(choices.Count)];
    }

    private int CountPlayersUsing(string colour)
    {
        var count = 0;
        foreach (var usedColour in _playerColours.Values)
        {
            if (usedColour == colour)
            {
                count++;
            }
        }
        return count;
    }

    public void PlayerLeft(string playerName)
    {
        _playerColours.Remove(playerName);
    }

    public void HandleAction(string playerName, string type, JsonElement payload)
    {
        if (type != "send-message") 
        {
            return; 
        }

        string? text = null;
        if (payload.ValueKind == JsonValueKind.Object)
        {
            if (payload.TryGetProperty("text", out var value))
            {
                var rawText = value.GetString();
                if (rawText != null)
                {
                    text = rawText.Trim();
                }
            }
        }

        if (string.IsNullOrEmpty(text)) 
        {
            return;
        }

        if (text.Length > MaxMessageLength) 
        {
            text = text[..MaxMessageLength];
        }

        _messages.Add(new ChatMessage(playerName, text, _playerColours.GetValueOrDefault(playerName, "#000000")));
        _total++;
        if (_messages.Count > MaxMessages) 
        { 
            _messages.RemoveAt(0); 
        }
    }

    public object GetHostView()
    {
        return new { messages = _messages.ToArray(), total = _total };
    }

    public void Reset()
    {
        _messages.Clear();
        _playerColours.Clear();
        _total = 0;
    }
}