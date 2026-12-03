import { Suspense, useEffect, useRef, useState } from "react";
import type { HubConnection } from "@microsoft/signalr";
import { useNavigate, useParams } from "react-router";
import { QRCodeSVG } from "qrcode.react";
import { findGame } from "../games/registry";
import { api } from "../lib/api";
import { connect, friendlyError } from "../lib/connection";
import { joinUrl } from "../lib/joinUrl";
import joinSound from "../assets/Host-PlayerJoins.wav";
import leaveSound from "../assets/Host-PlayerLeaves.wav";

export default function GameScreen() {
  const { gameId = "" } = useParams();
  const navigate = useNavigate();
  const game = findGame(gameId);
  const [error, setError] = useState<string | null>(null);
  const [view, setView] = useState<unknown>(null);
  const [players, setPlayers] = useState<string[]>([]);
  const [maxPlayers, setMaxPlayers] = useState<number | null>(null);
  const [connection, setConnection] = useState<HubConnection | null>(null);
  const [url, setUrl] = useState("");
  const playerCount = useRef<number | null>(null);

  useEffect(() => {
    if (!game) return;
    let stopped = false;
    let stop = () => {
      stopped = true;
    };

    joinUrl(game.id).then(setUrl, (e) => setError(e.message));
    api("POST", `/games/${game.id}/host`)
      .then(() => {
        if (stopped) return;
        const connection = connect((c) => c.invoke("WatchAsHost", game.id), setError);
        connection.on("HostView", setView);
        connection.on("Players", (names: string[], max: number | null) => {
          if (playerCount.current !== null && names.length !== playerCount.current) {
            new Audio(names.length > playerCount.current ? joinSound : leaveSound).play().catch(() => {});
          }
          playerCount.current = names.length;
          setPlayers(names);
          setMaxPlayers(max);
        });
        setConnection(connection);
        stop = () => connection.stop();
      })
      .catch((e) => setError(e.message));

    return () => stop();
  }, [game]);

  if (!game) return <p>Error 404: Unknown game "{gameId}".</p>;
  if (error) return <p>{error}</p>;

  const send = async (type: string, payload: unknown) => {
    await connection?.invoke<void>("HostAction", game.id, type, payload).catch((e) => setError(friendlyError(e)));
  };

  const endSession = async () => {
    if (!confirm("End the session? Everyone will need to join again.")) return;
    try {
      await api("DELETE", `/games/${game.id}/host`);
      navigate("/");
    } catch (e) {
      setError((e as Error).message);
    }
  };

  return (
    <main className="host">
      <section>
        <Suspense fallback={<p>Loading…</p>}>
          <game.HostView view={view} send={send} />
        </Suspense>
      </section>

      <aside>
        <h2>Join on your phone</h2>
        {url && <QRCodeSVG value={url} size={200} marginSize={2} />}
        <div className="players">
          <h3>
            Players online: {players.length}
            {maxPlayers !== null && `/${maxPlayers}`}
          </h3>
          <ul>
            {players.map((name) => (
              <li key={name}>{name}</li>
            ))}
          </ul>
        </div>
        <button onClick={endSession}>End session</button>
      </aside>
    </main>
  );
}