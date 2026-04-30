import { useEffect, useState } from 'react';
import type { GameSummary, Genre, CreateGameData } from './types';
import { getGames, getGenres, createGame, deleteGame } from './api';
import GameList from './components/GameList';
import GameForm from './components/GameForm';
import './App.css';

export default function App() {
  const [games, setGames] = useState<GameSummary[]>([]);
  const [genres, setGenres] = useState<Genre[]>([]);
  const [loading, setLoading] = useState(true);

  async function loadGames() {
    const data = await getGames();
    setGames(data);
  }

  useEffect(() => {
    async function init() {
      const [gamesData, genresData] = await Promise.all([getGames(), getGenres()]);
      setGames(gamesData);
      setGenres(genresData);
      setLoading(false);
    }
    init();
  }, []);

  async function handleAdd(data: CreateGameData) {
    await createGame(data);
    await loadGames();
  }

  async function handleDelete(id: number) {
    await deleteGame(id);
    setGames(prev => prev.filter(g => g.id !== id));
  }

  return (
    <div className="app">
      <header className="header">
        <h1>GameStore</h1>
        <span className="subtitle">ASP.NET Core + React</span>
      </header>

      <main className="main">
        <section className="section">
          <h2 className="section-title">Games ({games.length})</h2>
          {loading ? <p className="empty">Loading...</p> : <GameList games={games} onDelete={handleDelete} />}
        </section>

        <aside className="sidebar">
          <GameForm genres={genres} onSubmit={handleAdd} />
        </aside>
      </main>
    </div>
  );
}
