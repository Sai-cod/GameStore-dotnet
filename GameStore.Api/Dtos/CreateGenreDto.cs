using System;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Net.Http.Headers;

namespace GameStore.Api.Dtos;

public record CreateGenreDto(
    string name
);
