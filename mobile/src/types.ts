export type GameClubClue = {
  clubName: string;
  country?: string | null;
  league?: string | null;
  joined?: string | null;
  left?: string | null;
};

export type GameClubStatClue = {
  clubName: string;
  appearances: number;
  goals: number;
  assists: number;
  minutesPlayed: number;
};

export type GameSeasonStatClue = {
  season: string;
  appearances: number;
  goals: number;
  assists: number;
};

export type GameRound = {
  roundId: string;
  expiresAt: string;
  wordLengths: number[];
  clubs: GameClubClue[];
  clubStats: GameClubStatClue[];
  seasonStats: GameSeasonStatClue[];
};

export type GuessResult = {
  correct: boolean;
  playerName?: string | null;
};

export type LetterCheckResult = {
  correct: boolean;
  completed: boolean;
  playerName?: string | null;
};

export type LetterState = 'empty' | 'correct' | 'wrong';

export type LetterBox = {
  value: string;
  state: LetterState;
};
