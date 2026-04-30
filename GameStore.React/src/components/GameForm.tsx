import { useState } from 'react';
import type { Genre, CreateGameData } from '../types';

interface Props {
  genres: Genre[];
  onSubmit: (data: CreateGameData) => Promise<void>;
}

export default function GameForm({ genres, onSubmit }: Props) {
  const [name, setName] = useState('');
  const [genreID, setGenreID] = useState<number>(genres[0]?.id ?? 0);
  const [price, setPrice] = useState('');
  const [releaseDate, setReleaseDate] = useState('');
  const [loading, setLoading] = useState(false);

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    setLoading(true);
    await onSubmit({ name, genreID, price: parseFloat(price), releaseDate });
    setName('');
    setPrice('');
    setReleaseDate('');
    setLoading(false);
  }

  return (
    <form onSubmit={handleSubmit} className="game-form">
      <h2>Add Game</h2>
      <div className="form-group">
        <label>Name</label>
        <input value={name} onChange={e => setName(e.target.value)} required maxLength={50} />
      </div>
      <div className="form-group">
        <label>Genre</label>
        <select value={genreID} onChange={e => setGenreID(Number(e.target.value))}>
          {genres.map(g => <option key={g.id} value={g.id}>{g.name}</option>)}
        </select>
      </div>
      <div className="form-group">
        <label>Price ($)</label>
        <input type="number" step="0.01" min="1" max="99.99" value={price} onChange={e => setPrice(e.target.value)} required />
      </div>
      <div className="form-group">
        <label>Release Date</label>
        <input type="date" value={releaseDate} onChange={e => setReleaseDate(e.target.value)} required />
      </div>
      <button type="submit" disabled={loading} className="btn btn-primary">
        {loading ? 'Adding...' : 'Add Game'}
      </button>
    </form>
  );
}
