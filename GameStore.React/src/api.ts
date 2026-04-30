import type { CreateGameData, GameSummary, Genre } from './types';

const BASE = '/api';

export async function getGames(): Promise<GameSummary[]> {
  const res = await fetch(`${BASE}/games`);
  return res.json();
}

export async function getGenres(): Promise<Genre[]> {
  const res = await fetch(`${BASE}/genres`);
  return res.json();
}

export async function createGame(data: CreateGameData): Promise<void> {
  await fetch(`${BASE}/games`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(data),
  });
}

export async function deleteGame(id: number): Promise<void> {
  await fetch(`${BASE}/games/${id}`, { method: 'DELETE' });
}
