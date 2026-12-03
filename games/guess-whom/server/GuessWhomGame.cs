using System.Text.Json;
using AndyBox.Sdk;

namespace GuessWhom.Server;

public record GuessResult(string Guesser, string Opponent, string Guess, string Answer, bool Correct, string Winner);

public class GuessWhomGame : IGame
{
    private string _phase = GamePhase.ChoosingSet;
    private string? _setId;
    private readonly List<string> _faces = [];
    private readonly List<string> _players = [];
    private readonly Dictionary<string, string> _secrets = [];
    private readonly Dictionary<string, HashSet<string>> _crossedOut = [];
    private string? _turn;
    private GuessResult? _result;
    private string? _message;
    private string? _redPlayer;

    public string Id
    {
        get
        {
            return "guess-whom";
        }
    }

    public int? MaxPlayers
    {
        get
        {
            return 2;
        }
    }

    public void PlayerJoined(string playerName)
    {
        _players.Add(playerName);
    }

    public void PlayerLeft(string playerName)
    {
        _players.Remove(playerName);

        if (_phase == GamePhase.PickingCharacters || _phase == GamePhase.Playing)
        {
            BackToSetSelection();
            _message = $"{playerName} left the game.";
        }
    }

    public void HandleHostAction(string type, JsonElement payload)
    {
        if (type == "play" && _phase == GamePhase.ChoosingSet && _players.Count == 2)
        {
            Play(payload);
        }
        else if (type == "finish" && _phase == GamePhase.Result)
        {
            BackToSetSelection();
        }
    }

    private void Play(JsonElement payload)
    {
        var setId = ReadString(payload, "set");
        if (setId is null || !payload.TryGetProperty("faces", out var faces) || faces.ValueKind != JsonValueKind.Array)
        {
            return;
        }

        _faces.Clear();
        foreach (var face in faces.EnumerateArray())
        {
            var name = face.GetString();
            if (!string.IsNullOrEmpty(name) && !_faces.Contains(name))
            {
                _faces.Add(name);
            }
        }

        if (_faces.Count < 2)
        {
            return;
        }

        _setId = setId;
        _message = null;
        _redPlayer = _players[Random.Shared.Next(_players.Count)];
        _phase = GamePhase.PickingCharacters;
    }

    // ----- The phones -----

    public void HandleAction(string playerName, string type, JsonElement payload)
    {
        if (type == "pick" && _phase == GamePhase.PickingCharacters)
        {
            PickCharacter(playerName, ReadString(payload, "face"));
        }
        else if (type == "cross-out" && _phase == GamePhase.Playing)
        {
            ToggleCrossedOut(playerName, ReadString(payload, "face"));
        }
        else if (type == "end-turn" && _phase == GamePhase.Playing && _turn == playerName)
        {
            _turn = OpponentOf(playerName);
        }
        else if (type == "guess" && _phase == GamePhase.Playing && _turn == playerName)
        {
            Guess(playerName, ReadString(payload, "face"));
        }
    }

    private void PickCharacter(string playerName, string? face)
    {
        if (face is null || !_faces.Contains(face) || _secrets.ContainsKey(playerName))
        {
            return;
        }

        _secrets[playerName] = face;

        if (_secrets.Count == 2)
        {
            _phase = GamePhase.Playing;
            _turn = _redPlayer;
            foreach (var player in _players)
            {
                _crossedOut[player] = [];
            }
        }
    }

    private void ToggleCrossedOut(string playerName, string? face)
    {
        if (face is null || !_faces.Contains(face) || !_crossedOut.TryGetValue(playerName, out var crossed))
        {
            return;
        }

        if (!crossed.Remove(face))
        {
            crossed.Add(face);
        }
    }

    private void Guess(string playerName, string? face)
    {
        if (face is null || !_faces.Contains(face))
        {
            return;
        }

        var opponent = OpponentOf(playerName);
        var answer = _secrets[opponent];
        var correct = face == answer;

        string winner;
        if (correct)
        {
            winner = playerName;
        }
        else
        {
            winner = opponent;
        }

        _result = new GuessResult(playerName, opponent, face, answer, correct, winner);
        _phase = GamePhase.Result;
    }

    public object GetHostView()
    {
        return new
        {
            phase = _phase,
            set = _setId,
            faces = _faces.ToArray(),
            players = _players.ToArray(),
            turn = _turn,
            result = _result,
            message = _message,
            red = _redPlayer,
            blue = BluePlayer(),
        };
    }

    public object? GetPlayerView(string playerName)
    {
        var crossed = new List<string>();
        if (_crossedOut.TryGetValue(playerName, out var playerCrossed))
        {
            crossed.AddRange(playerCrossed);
        }

        string? mySecret = null;
        if (_secrets.TryGetValue(playerName, out var secret))
        {
            mySecret = secret;
        }

        return new
        {
            phase = _phase,
            set = _setId,
            faces = _faces.ToArray(),
            playerCount = _players.Count,
            team = TeamOf(playerName),
            mySecret = mySecret,
            crossedOut = crossed.ToArray(),
            turn = _turn,
            result = _result,
            message = _message,
        };
    }

    public void Reset()
    {
        BackToSetSelection();
        _players.Clear();
        _message = null;
    }

    private void BackToSetSelection()
    {
        _phase = GamePhase.ChoosingSet;
        _setId = null;
        _faces.Clear();
        _secrets.Clear();
        _crossedOut.Clear();
        _turn = null;
        _result = null;
        _redPlayer = null;
    }

    private string? BluePlayer()
    {
        if (_redPlayer is null)
        {
            return null;
        }

        return OpponentOf(_redPlayer);
    }

    private string? TeamOf(string playerName)
    {
        if (_redPlayer is null)
        {
            return null;
        }

        if (playerName == _redPlayer)
        {
            return "red";
        }

        return "blue";
    }

    private string OpponentOf(string playerName)
    {
        foreach (var player in _players)
        {
            if (player != playerName)
            {
                return player;
            }
        }

        return playerName;
    }

    private static string? ReadString(JsonElement payload, string property)
    {
        if (payload.ValueKind != JsonValueKind.Object || !payload.TryGetProperty(property, out var value) || value.ValueKind != JsonValueKind.String)
        {
            return null;
        }

        return value.GetString();
    }
}