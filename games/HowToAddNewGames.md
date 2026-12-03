# Adding a game

Back to **[ReadMe.md](../ReadMe.md)**

## 1. Add the game folder

Create `games/new-game/` with a `game.json`:

```json
{
  "name": "New Game",
  "description": "What the game is about."
}
```

The folder name is the game's id. Optionally add a `logo.png` next to `game.json`.

## 2. Add the React files

Create `games/new-game/client/` with these two files.

`HostView.tsx` (the TV):

```tsx
import type { HostViewProps } from "../../../client/src/games/registry";

export default function HostView({ view }: HostViewProps) {
  return <h1>New Game</h1>;
}
```

`PlayerView.tsx` (the phones):

```tsx
import type { PlayerViewProps } from "../../../client/src/games/registry";

export default function PlayerView({ send, playerName, leave }: PlayerViewProps) {
  function press() {
    send("press", {});
  }

  return (
    <>
      <p>Playing as {playerName}</p>
      <button onClick={press}>Press</button>
      <button onClick={leave}>Leave game</button>
    </>
  );
}
```

**Every game must have a button that calls `leave()`**, otherwise players can't leave. `leave()` already asks "Are you sure?".

## 3. Add the C# project

From the `AndyBox` folder, run:

```bash
dotnet new classlib -o games/new-game/server -n NewGame.Server
```

```bash
dotnet sln add games/new-game/server
```

```bash
dotnet add games/new-game/server reference server/AndyBox.Sdk
```

```bash
dotnet add server/AndyBox.Host reference games/new-game/server
```

Delete `games/new-game/server/Class1.cs`, and add `NewGameGame.cs`:

```csharp
using System.Text.Json;
using AndyBox.Sdk;

namespace NewGame.Server;

public class NewGameGame : IGame
{
    public string Id
    {
        get
        {
            return "new-game";
        }
    }

    public void HandleAction(string playerName, string type, JsonElement payload) {}

    public object GetHostView()
    {
        return new { };
    }

    public void Reset() {}
}
```

## 4. Register the game

In `server/AndyBox.Host/Program.cs`, add at the top:

```csharp
using NewGame.Server;
```

and under `// Add new games here:`:

```csharp
builder.Services.AddSingleton<IGame, NewGameGame>();
```
