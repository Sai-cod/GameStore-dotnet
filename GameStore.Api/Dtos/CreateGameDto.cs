using System.ComponentModel.DataAnnotations;

namespace GameStore.Api.Dtos;

public record createGameDto(
    [Required] string Name,
    [Range(1, 50)] int GenreId,
    [Range(1, 120)] decimal Price,
    DateOnly ReleaseDate
);

