export interface GameSummary {
  id: number;
  name: string;
  genre: string;
  price: number;
  releaseDate: string;
}

export interface Genre {
  id: number;
  name: string;
}

export interface CreateGameData {
  name: string;
  genreID: number;
  price: number;
  releaseDate: string;
}
