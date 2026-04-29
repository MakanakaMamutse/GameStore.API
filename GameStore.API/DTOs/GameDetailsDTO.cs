namespace GameStore.API.DTOs;

public record GameDetailsDTO(
    int Id,
    string Name,
    int Genre,
    decimal Price,
    DateOnly ReleaseDate
);
