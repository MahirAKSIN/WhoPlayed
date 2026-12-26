import { GameRound, GuessResult, LetterCheckResult } from './types';

async function readError(response: Response) {
  try {
    const body = await response.json();
    if (body?.message) {
      return String(body.message);
    }
  } catch {
    // ignore parse errors
  }

  return `İstek başarısız oldu (${response.status}).`;
}

export async function startRound(apiUrl: string): Promise<GameRound> {
  const response = await fetch(`${apiUrl}/api/game/round`);
  if (!response.ok) {
    throw new Error(await readError(response));
  }

  return response.json();
}

export async function submitGuess(
  apiUrl: string,
  roundId: string,
  name: string,
): Promise<GuessResult> {
  const response = await fetch(`${apiUrl}/api/game/round/${roundId}/guess`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify({ name }),
  });

  if (!response.ok) {
    throw new Error(await readError(response));
  }

  return response.json();
}

export async function checkLetter(
  apiUrl: string,
  roundId: string,
  index: number,
  letter: string,
): Promise<LetterCheckResult> {
  const response = await fetch(`${apiUrl}/api/game/round/${roundId}/letter`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify({ index, letter }),
  });

  if (!response.ok) {
    throw new Error(await readError(response));
  }

  return response.json();
}
