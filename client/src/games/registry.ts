import { lazy, type ComponentType, type LazyExoticComponent } from "react";
import defaultLogo from "../assets/default-logo.png";

export type HostViewProps = {
  view: unknown;
  send: (type: string, payload: unknown) => Promise<void>;
};
export type PlayerViewProps = {
  view: unknown;
  send: (type: string, payload: unknown) => Promise<void>;
  playerName: string;
  leave: () => void;
};

type GameInfo = {
  name?: string;
  description?: string;
};

export type Game = {
  id: string;
  name: string;
  description: string;
  logo: string;
  HostView: LazyExoticComponent<ComponentType<HostViewProps>>;
  PlayerView: LazyExoticComponent<ComponentType<PlayerViewProps>>;
};

const infos = import.meta.glob<GameInfo>("@games/*/game.json", { eager: true, import: "default" });
const logos = import.meta.glob<string>("@games/*/logo.png", { eager: true, import: "default" });
const hostViews = import.meta.glob<{ default: ComponentType<HostViewProps> }>("@games/*/client/HostView.tsx");
const playerViews = import.meta.glob<{ default: ComponentType<PlayerViewProps> }>("@games/*/client/PlayerView.tsx");

function gameIdFromPath(path: string): string {
  return path.match(/games\/([^/]+)\//)?.[1] ?? path;
}

function findForGame<T>(files: Record<string, T>, id: string): T | undefined {
  return Object.entries(files).find(([path]) => gameIdFromPath(path) === id)?.[1];
}

export const games: Game[] = Object.entries(infos)
  .flatMap(([path, info]) => {
    const id = gameIdFromPath(path);
    const loadHostView = findForGame(hostViews, id);
    const loadPlayerView = findForGame(playerViews, id);

    if (!loadHostView || !loadPlayerView) {
      console.warn(`Game "${id}" needs client/HostView.tsx and client/PlayerView.tsx, so it was skipped.`);
      return [];
    }

    return [
      {
        id,
        name: info.name ?? id,
        description: info.description ?? "",
        logo: findForGame(logos, id) ?? defaultLogo,
        HostView: lazy(loadHostView),
        PlayerView: lazy(loadPlayerView),
      },
    ];
  })
  .sort((a, b) => a.name.localeCompare(b.name));

export function findGame(id: string): Game | undefined {
  return games.find((game) => game.id === id);
}
