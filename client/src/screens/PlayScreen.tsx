import { Suspense, useEffect, useState } from "react";
import { Navigate, useNavigate, useParams } from "react-router";
import type { HubConnection } from "@microsoft/signalr";
import { findGame } from "../games/registry";
import { api, ApiError } from "../lib/api";
import { connect, friendlyError } from "../lib/connection";

export default function PlayScreen() {
  const { gameId = "" } = useParams();
  const navigate = useNavigate();
  const game = findGame(gameId);
  const [me, setMe] = useState<{ name: string } | null | "unknown">("unknown");
  const [connection, setConnection] = useState<HubConnection | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [view, setView] = useState<unknown>(null);

  useEffect(() => {
    if (!game) return;
    let stopped = false;
    let stop = () => {
      stopped = true;
    };

    api<{ name: string }>("GET", `/games/${game.id}/players/me`)
      .then((player) => {
        if (stopped) return;
        setMe(player);
        const c = connect((c) => c.invoke("WatchAsPlayer", game.id), setError);
        c.on("PlayerView", setView);
        c.on("SessionEnded", () => navigate(`/join/${game.id}`, { replace: true }));
        setConnection(c);
        stop = () => c.stop();
      })
      .catch((e) => (e instanceof ApiError && e.status === 401 ? setMe(null) : setError(e.message)));

    return () => stop();
  }, [game, navigate]);

  if (!game) return <p>Error 404: Unknown game "{gameId}".</p>;
  if (error) return <p>{error}</p>;
  if (me === null) return <Navigate to={`/join/${game.id}`} replace />;
  if (me === "unknown" || !connection) return <p>Loading…</p>;

  const send = (type: string, payload: unknown) =>
    connection.invoke<void>("SendAction", game.id, type, payload).catch((e) => setError(friendlyError(e)));

  const leave = async () => {
    if (!confirm("Leave the game? You'll need to enter your name again to rejoin.")) return;
    try {
      await api("DELETE", `/games/${game.id}/players/me`);
      navigate(`/join/${game.id}`, { replace: true });
    } catch (e) {
      setError((e as Error).message);
    }
  };

  return (
    <main className="phone">
      <p>Playing as {me.name}</p>
      <Suspense fallback={<p>Loading…</p>}>
        <game.PlayerView view={view} send={send} />
      </Suspense>
      <button onClick={leave}>Leave game</button>
    </main>
  );
}