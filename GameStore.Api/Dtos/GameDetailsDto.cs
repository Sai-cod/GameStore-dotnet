using System.ComponentModel.DataAnnotations;

namespace GameStore.Api.Dtos;

public record GameDetailsDto(
    int Id,
    [Required] string Name,
    int GenreId,
    decimal Price,
    DateOnly ReleaseDate
);