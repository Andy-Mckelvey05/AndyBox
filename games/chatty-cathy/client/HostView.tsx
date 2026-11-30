import { useEffect, useRef } from "react";
import type { HostViewProps } from "../../../client/src/games/registry";
import messageSound from "./ChattyCathy-MessageReceived.wav";
import "@fontsource/dotgothic16/index.css";
import "./HostView.css";

type ChattyView = {
  messages: { name: string; text: string; colour: string }[];
  total: number;
};

export default function HostView({ view }: HostViewProps) {
  const { messages, total } = (view as ChattyView | null) ?? { messages: [], total: 0 };
  const messageCount = useRef<number | null>(null);

  useEffect(() => {
    if (view === null) return;
    if (messageCount.current !== null && total > messageCount.current) {
      new Audio(messageSound).play().catch(() => {});
    }
    messageCount.current = total;
  }, [view, total]);

  return (
    <div className="chatty">
      <h1>Chatty Cathy</h1>
      <ul className="chatty-messages">
        {messages.length === 0 && <li>No messages yet</li>}
        {[...messages].reverse().map((message, i) => (
          <li key={total - i}>
            <strong style={{ color: message.colour }}>{message.name}:</strong> {message.text}
          </li>
        ))}
      </ul>
    </div>
  );
}