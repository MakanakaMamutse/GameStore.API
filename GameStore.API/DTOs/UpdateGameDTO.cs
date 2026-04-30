using System.ComponentModel.DataAnnotations;

namespace GameStore.API.DTOs;

public record UpdateGameDTO(
    [Required][StringLength(50)] string Name,
    [Required][Range(1, 50)] int GenreID,
    [Required][Range(1, 99.99)] decimal Price,
    [Required] DateOnly ReleaseDate
);
