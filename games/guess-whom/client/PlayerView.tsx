import { useEffect, useState, type ReactNode } from "react";
import type { PlayerViewProps } from "../../../client/src/games/registry";
import FaceCard from "./FaceCard";
import FaceGrid from "./FaceGrid";
import { findFace, findSet, type CharacterSet } from "./sets";
import type { PlayerState } from "./types";
import "./shared.css";
import "./PlayerView.css";

export default function PlayerView({ view, send, playerName, leave }: PlayerViewProps) {
  const state = view as PlayerState | null;
  if (!state) return <div className="gw-phone" />;

  const set = findSet(state.set);
  const team = state.team ? ` gw-team-${state.team}` : "";

  if (state.phase === "choosing-set" || !set) {
    return (
      <div className="gw-phone">
        <p className="gw-playing-as">Playing as {playerName}</p>
        <div className="gw-centre">
          {state.message && <p className="gw-message">{state.message}</p>}
          <p className="gw-big-text">
            {state.playerCount < 2 ? "Waiting for another player to join…" : "Waiting for the host to choose a set…"}
          </p>
        </div>
        <button className="gw-button" onClick={leave}>
          Leave game
        </button>
      </div>
    );
  }

  if (state.phase === "picking") {
    if (state.mySecret) {
      return (
        <div className={"gw-phone" + team}>
          <Header playerName={playerName} leave={leave} />
          <div className="gw-centre">
            <p className="gw-big-text">Waiting for the other player to pick…</p>
            <div className="gw-small-card">
              <FaceCard face={findFace(set, state.mySecret)!} />
            </div>
          </div>
        </div>
      );
    }
    return <PickCharacter set={set} team={team} playerName={playerName} send={send} leave={leave} />;
  }

  if (state.phase === "result" && state.result) {
    const won = state.result.winner === playerName;
    return (
      <div className={(won ? "gw-phone gw-phone-won" : "gw-phone gw-phone-lost") + team}>
        <p className="gw-playing-as">Playing as {playerName}</p>
        <div className="gw-centre">
          <p className="gw-result">{won ? "You won!" : "You lost"}</p>
        </div>
      </div>
    );
  }

  return <Board set={set} state={state} team={team} playerName={playerName} send={send} leave={leave} />;
}

function Header({ playerName, leave, children }: { playerName: string; leave: () => void; children?: ReactNode }) {
  return (
    <div className="gw-header">
      <span className="gw-playing-as">Playing as {playerName}</span>
      <span className="gw-header-buttons">
        {children}
        <button className="gw-button gw-button-small" onClick={leave}>
          Leave
        </button>
      </span>
    </div>
  );
}

function PickCharacter({ set, team, playerName, send, leave }: { set: CharacterSet; team: string } & Omit<PlayerViewProps, "view">) {
  const [selected, setSelected] = useState<string | null>(null);

  const pickForMe = () => {
    const face = set.faces[Math.floor(Math.random() * set.faces.length)];
    setSelected(face.id);
  };

  return (
    <div className={"gw-phone" + team}>
      <Header playerName={playerName} leave={leave} />
      <p className="gw-instruction">Pick your character</p>
      <FaceGrid count={set.faces.length}>
        {set.faces.map((face) => (
          <FaceCard key={face.id} face={face} selected={selected === face.id} onClick={() => setSelected(face.id)} />
        ))}
      </FaceGrid>
      <div className="gw-bar">
        <button className="gw-button" onClick={pickForMe}>
          Pick for me
        </button>
        <button className="gw-button gw-button-main" disabled={!selected} onClick={() => send("pick", { face: selected })}>
          Select
        </button>
      </div>
    </div>
  );
}

function Board({ set, state, team, playerName, send, leave }: { set: CharacterSet; state: PlayerState; team: string } & Omit<PlayerViewProps, "view">) {
  const [showMine, setShowMine] = useState(false);
  const [guessing, setGuessing] = useState(false);
  const [guess, setGuess] = useState<string | null>(null);
  const myTurn = state.turn === playerName;

  useEffect(() => {
    if (!myTurn) {
      setGuessing(false);
      setGuess(null);
    }
  }, [myTurn]);

  const tapFace = (faceId: string) => {
    if (guessing) {
      setGuess(faceId);
    } else {
      send("cross-out", { face: faceId });
    }
  };

  const mine = findFace(set, state.mySecret);

  return (
    <div className={(guessing ? "gw-phone gw-phone-guessing" : "gw-phone") + team}>
      <Header playerName={playerName} leave={leave}>
        <button className="gw-button gw-button-small" onClick={() => setShowMine(true)}>
          See my character
        </button>
      </Header>

      {guessing && <p className="gw-instruction">Tap the character you think they have</p>}

      <FaceGrid count={set.faces.length}>
        {set.faces.map((face) => (
          <FaceCard
            key={face.id}
            face={face}
            crossedOut={state.crossedOut.includes(face.id)}
            selected={guessing && guess === face.id}
            onClick={() => tapFace(face.id)}
          />
        ))}
      </FaceGrid>

      {myTurn ? (
        <div className={guessing ? "gw-bar gw-bar-your-turn gw-bar-guessing" : "gw-bar gw-bar-your-turn"}>
          <span className="gw-your-turn">{guessing ? "Make your guess" : "Your turn"}</span>
          {guessing ? (
            <>
              <button className="gw-button" onClick={() => { setGuessing(false); setGuess(null); }}>
                Cancel
              </button>
              <button className="gw-button gw-button-main" disabled={!guess} onClick={() => send("guess", { face: guess })}>
                Confirm guess
              </button>
            </>
          ) : (
            <>
              <button className="gw-button" onClick={() => setGuessing(true)}>
                Guess
              </button>
              <button className="gw-button gw-button-main" onClick={() => send("end-turn", {})}>
                End turn
              </button>
            </>
          )}
        </div>
      ) : (
        <div className="gw-bar gw-bar-your-turn gw-bar-waiting" aria-hidden="true">
          <span className="gw-your-turn">It's {state.turn}'s turn</span>
          <button className="gw-button" tabIndex={-1} disabled>
            Guess
          </button>
          <button className="gw-button" tabIndex={-1} disabled>
            End turn
          </button>
        </div>
      )}

      {showMine && mine && (
        <div className="gw-popup" onClick={() => setShowMine(false)}>
          <div className="gw-popup-card">
            <p>Your character</p>
            <FaceCard face={mine} />
          </div>
        </div>
      )}
    </div>
  );
}
