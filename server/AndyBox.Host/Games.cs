using AndyBox.Sdk;

namespace AndyBox.Host;

public class Games(IEnumerable<IGame> games)
{
    public readonly object Lock = new();
    public IGame? Find(string gameId)
    {
        foreach (var game in games)
        {
            if (game.Id == gameId)
            {
                return game;
            }
        }

        return null;
    }
}
