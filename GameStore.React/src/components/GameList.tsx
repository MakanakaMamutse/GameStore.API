import type { GameSummary } from '../types';

interface Props {
  games: GameSummary[];
  onDelete: (id: number) => void;
}

export default function GameList({ games, onDelete }: Props) {
  if (games.length === 0) {
    return <p className="empty">No games yet. Add one!</p>;
  }

  return (
    <div className="game-list">
      {games.map(game => (
        <div key={game.id} className="game-card">
          <div className="game-card-info">
            <h3>{game.name}</h3>
            <span className="badge">{game.genre}</span>
            <div className="game-meta">
              <span>${game.price.toFixed(2)}</span>
              <span>{new Date(game.releaseDate).getFullYear()}</span>
            </div>
          </div>
          <button className="btn btn-danger" onClick={() => onDelete(game.id)}>
            Delete
          </button>
        </div>
      ))}
    </div>
  );
}
