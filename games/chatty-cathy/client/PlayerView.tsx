import { useState } from "react";
import type { PlayerViewProps } from "../../../client/src/games/registry";
import "@fontsource/dotgothic16/index.css";
import "./PlayerView.css";

export default function PlayerView({ send, playerName, leave }: PlayerViewProps) {
  const [text, setText] = useState("");

  return (
    <div className="chatty-phone">
      <p>Playing as {playerName}</p>
      <form
        onSubmit={async (e) => {
          e.preventDefault();
          if (!text.trim()) return;
          await send("send-message", { text: text.trim() });
          setText("");
        }}
      >
        <input value={text} onChange={(e) => setText(e.target.value)} placeholder="Type a message" maxLength={200} />
        <button type="submit">Send</button>
      </form>
      <button className="chatty-leave" onClick={leave}>Leave game</button>
    </div>
  );
}