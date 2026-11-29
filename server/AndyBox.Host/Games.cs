using AndyBox.Sdk;

namespace AndyBox.Host;

public class Games(IEnumerable<IGame> games)
{
    public readonly object Lock = new();
    public IGame? Find(string gameId) => games.FirstOrDefault(g => g.Id == gameId);
}
