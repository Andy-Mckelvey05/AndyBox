// Matches what GuessWhomGame.cs sends.

export type Phase = "choosing-set" | "picking" | "playing" | "result";

export type GuessResult = {
  guesser: string;
  opponent: string;
  guess: string;
  answer: string;
  correct: boolean;
  winner: string;
};

export type HostState = {
  phase: Phase;
  set: string | null;
  faces: string[];
  players: string[];
  turn: string | null;
  result: GuessResult | null;
  message: string | null;
};

export type PlayerState = {
  phase: Phase;
  set: string | null;
  faces: string[];
  playerCount: number;
  mySecret: string | null;
  crossedOut: string[];
  turn: string | null;
  result: GuessResult | null;
  message: string | null;
};
