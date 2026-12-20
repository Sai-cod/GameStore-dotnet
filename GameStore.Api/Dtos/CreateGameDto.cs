using System.ComponentModel.DataAnnotations;

namespace GameStore.Api.Dtos;

public record createGameDto(
    [Required] string Name,
    [Required] string Genre,
    [Required] decimal Price,
    [Required] DateOnly ReleaseDate
);

