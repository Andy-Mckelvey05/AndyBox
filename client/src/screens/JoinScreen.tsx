import { useEffect, useState } from "react";
import { useNavigate, useParams } from "react-router";
import { findGame } from "../games/registry";
import { api, ApiError } from "../lib/api";

export default function JoinScreen() {
  const { gameId = "" } = useParams();
  const navigate = useNavigate();
  const game = findGame(gameId);
  const [name, setName] = useState("");
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (game)
      api("GET", `/games/${game.id}/players/me`).then(
        () => navigate(`/play/${game.id}`, { replace: true }),
        () => {},
      );
  }, [game, navigate]);

  if (!game) return <p>Error 404: Unknown game "{gameId}".</p>;

  return (
    <div className="shell">
      <main className="phone">
        <p className="wordmark wordmark-small">
          Andy<span>Box</span>
        </p>
        <form
          className="join-card"
          onSubmit={async (e) => {
            e.preventDefault();
            if (!name.trim()) return;
            try {
              await api("POST", `/games/${game.id}/players`, { name });
              navigate(`/play/${game.id}`, { replace: true });
            } catch (err) {
              const max = err instanceof ApiError ? err.data?.maxPlayers : undefined;
              setError(max ? `Error 409: ${game.name} has a max of ${max} players.` : (err as Error).message);
            }
          }}
        >
          <h1>Join {game.name}</h1>
          <input
            value={name}
            onChange={(e) => setName(e.target.value)}
            placeholder="Your name"
            maxLength={35}
            autoFocus
          />
          <button type="submit">Join</button>
          {error && <p>{error}</p>}
        </form>
      </main>
    </div>
  );
}