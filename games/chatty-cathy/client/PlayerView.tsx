import { useState } from "react";
import type { PlayerViewProps } from "../../../client/src/games/registry";

export default function PlayerView({ send }: PlayerViewProps) {
  const [text, setText] = useState("");

  return (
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
  );
}
