import { useEffect, useRef, useState } from "react";
import type { HostViewProps } from "../../../client/src/games/registry";
import FaceCard from "./FaceCard";
import FaceGrid from "./FaceGrid";
import { characterSets, findFace, findSet } from "./sets";
import type { GuessResult, HostState } from "./types";
import wonSound from "./GuessWhom-GameWon.wav";
import lostSound from "./GuessWhom-GameLost.wav";
import nextTurnSound from "./GuessWhom-NextTurn.wav";
import "./shared.css";
import "./HostView.css";

export default function HostView({ view, send }: HostViewProps) {
  const state = view as HostState | null;
  const [preview, setPreview] = useState<string | null>(null);
  const lastTurn = useRef<string | null>(null);

  useEffect(() => {
    if (state?.phase !== "playing") {
      lastTurn.current = null;
      return;
    }
    if (lastTurn.current !== null && lastTurn.current !== state.turn) {
      new Audio(nextTurnSound).play().catch(() => {});
    }
    lastTurn.current = state.turn;
  }, [state?.phase, state?.turn]);

  if (!state) return <div className="gw-tv" />;

  const set = findSet(state.set);
  const previewSet = findSet(preview);
  const enoughPlayers = state.players.length === 2;
  let teamClass = "";
  if (state.phase === "playing") {
    teamClass = state.turn === state.red ? " gw-tv-red" : " gw-tv-blue";
  }

  return (
    <div className={`gw-tv${teamClass}`}>
      <h1 className="gw-title">Guess Whom</h1>

      {state.phase === "choosing-set" && previewSet && (
        <>
          {state.message && <p className="gw-message">{state.message}</p>}
          <div className="gw-status">
            <div className="gw-preview-title">
              <img src={previewSet.logo} alt="" />
              <div>
                <h2>{previewSet.name}</h2>
                <p>{previewSet.description}</p>
              </div>
            </div>
            <div className="gw-preview-buttons">
              <button className="gw-button" onClick={() => setPreview(null)}>
                Back
              </button>
              <button
                className="gw-button gw-button-main"
                disabled={!enoughPlayers}
                onClick={() => send("play", { set: previewSet.id, faces: previewSet.faces.map((face) => face.id) })}
              >
                {enoughPlayers ? "Play" : `Waiting for players (${state.players.length}/2)`}
              </button>
            </div>
          </div>
          <FaceGrid count={previewSet.faces.length}>
            {previewSet.faces.map((face) => (
              <FaceCard key={face.id} face={face} />
            ))}
          </FaceGrid>
        </>
      )}

      {state.phase === "choosing-set" && !previewSet && (
        <>
          {state.message && <p className="gw-message">{state.message}</p>}
          <h2>Choose a character set</h2>
          <div className="gw-set-list">
            {characterSets.map((option) => (
              <button
                key={option.id}
                className="gw-set-card"
                onClick={() => setPreview(option.id)}
              >
                <img src={option.logo} alt="" />
                <strong>{option.name}</strong>
                <span>{option.description}</span>
                <span className="gw-set-count">{option.faces.length} characters</span>
              </button>
            ))}
          </div>
        </>
      )}

      {state.phase === "picking" && set && (
        <>
          <h2 className="gw-turn">Pick your characters!</h2>
          <FaceGrid count={set.faces.length}>
            {set.faces.map((face) => (
              <FaceCard key={face.id} face={face} />
            ))}
          </FaceGrid>
        </>
      )}

      {state.phase === "playing" && set && (
        <>
          <h2 className={state.turn === state.red ? "gw-turn gw-text-red" : "gw-turn gw-text-blue"}>{state.turn}'s turn</h2>
          <FaceGrid count={set.faces.length}>
            {set.faces.map((face) => (
              <FaceCard key={face.id} face={face} />
            ))}
          </FaceGrid>
        </>
      )}

      {state.phase === "result" && state.result && (
        <Reveal key={`${state.result.guesser}-${state.result.guess}`} result={state.result} send={send} setId={state.set} />
      )}
    </div>
  );
}

function Reveal({ result, send, setId }: { result: GuessResult; send: HostViewProps["send"]; setId: string | null }) {
  const set = findSet(setId);
  const guess = findFace(set, result.guess);
  const answer = findFace(set, result.answer);
  const sendRef = useRef(send);
  sendRef.current = send;

  useEffect(() => {
    new Audio(result.correct ? wonSound : lostSound).play().catch(() => {});
    const timer = setTimeout(() => sendRef.current("finish", {}), 6000);
    return () => clearTimeout(timer);
  }, []);

  return (
    <div className="gw-modal">
      <div className="gw-reveal">
        <div className="gw-reveal-column">
          <p>{result.guesser}'s guess</p>
          {guess && <FaceCard face={guess} />}
        </div>
        <div className="gw-reveal-column">
          <p>{result.opponent}'s character</p>
          {answer && <FaceCard face={answer} />}
        </div>
      </div>
      <p className={result.correct ? "gw-winner gw-winner-correct" : "gw-winner gw-winner-wrong"}>
        {result.correct ? "Correct!" : "Incorrect!"}
      </p>
    </div>
  );
}
