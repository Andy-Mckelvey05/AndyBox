# Guess Whom

Back to **[ReadMe.md](../../ReadMe.md)**

A two-player guessing game for people in the same room. Each player secretly picks a character, then they take turns asking each other questions out loud and crossing out faces on their phone until someone makes a guess.

## Rules

| Info | Value |
|---|---|
| Players | 2 |
| Characters | 24 in the default set (other sets can have any number) |
| First turn | Random |
| On your turn | Cross out faces, then **End turn**, or **Guess** |
| Off your turn | You can still cross out faces, but you can't guess |
| Guessing | Right: you win. Wrong: the other player wins. |
| Someone leaves mid-game | The game ends and goes back to set selection |

## Character sets

Each set is a folder in `sets/`:

| File | What it is |
|---|---|
| `set.json` | The set's name and description |
| `logo.png` | Shown on the set selection screen (optional) |
| `faces/*.png` | One square image per character. The file name is the character's name. |

Only `sets/default` is committed to git. Any other set folders stay on your PC.
