using System;
using System.Runtime.InteropServices.Marshalling;
using GameStore.Api.Data;
using GameStore.Api.Dtos;
using GameStore.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;

namespace GameStore.Api.Endpoints;

public static class GameEndpoints
{
    public static void MapGamesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/games");

        //GET
        group.MapGet("/", async (GameStoreContext dbContext)
            => await dbContext.Games
                .Join(
                    dbContext.Genres,
                    game => game.GenreId,
                    genre => genre.Id,
                    (game, genre) => new GameSummaryDto(
                        game.Id,
                        game.Name,
                        genre.Name,
                        game.Price,
                        game.ReleaseDate
                    )
                )
            .ToListAsync());

        //GET BY ID
        group.MapGet("/{id}", async (int id, GameStoreContext dbContext) =>
        {
            var game = await dbContext.Games.FindAsync(id);

            GameDetailsDto gameDto = new GameDetailsDto(
                id,
                game.Name,
                game.GenreId,
                game.Price,
                game.ReleaseDate
            );

            return game is not null
                ? Results.Ok(gameDto)
                : Results.NotFound();
        })
        .WithName("getGame");

        // POST: Create a new game
        app.MapPost("/postGame", async (createGameDto newGame, GameStoreContext dbContext) =>
        {

            Game game = new()
            {
                Name = newGame.Name,
                GenreId = newGame.GenreId,
                Price = newGame.Price,
                ReleaseDate = newGame.ReleaseDate
            };

            dbContext.Games.Add(game); // just tell the ef core to keep the track of the update
            await dbContext.SaveChangesAsync(); // actually makes the changest to the database

            GameDetailsDto gameDto = new GameDetailsDto(
                game.Id,
                game.Name,
                game.GenreId,
                game.Price,
                game.ReleaseDate
            );

            return Results.CreatedAtRoute("getGame", new { id = gameDto.Id }, gameDto);
        });



        // UPDATE GAME WITH SPECIFIC ID
        app.MapPut("/updateGame/{id}", async (int id, UpdateGameDto updatedGame, GameStoreContext dbContext) =>
        {
            var existingGame = await dbContext.Games.FindAsync(id);
            if (existingGame is null)
            {
                return Results.NotFound();
            }
            existingGame.Name = updatedGame.Name;
            existingGame.GenreId = updatedGame.GenreId;
            existingGame.Price = updatedGame.Price;
            existingGame.ReleaseDate = updatedGame.ReleaseDate;

            var newGame = await dbContext.Games.FindAsync(id);



            await dbContext.SaveChangesAsync();

            return Results.CreatedAtRoute("getGame", new { id = id }, newGame);
        });


        //DELETE: DELETE ALL GAMES
        app.MapDelete("/delete", async (GameStoreContext dbContext) =>
        {
            await dbContext.Games.ExecuteDeleteAsync();
            return Results.Ok();
        });


        //DELETE - DELETE GAME WITH SPECIFIC ID
        app.MapDelete("/delete/{id}", async (int id, GameStoreContext DbContext) =>
        {
            await DbContext.Games
                           .Where(game => game.Id == id)
                           .ExecuteDeleteAsync();
            return Results.Ok();
        });


        //GET: Getting new Genres

        app.MapGet("/getGenres", async (GameStoreContext dbContext) =>
        {
            List<GenreDetails> genres = await dbContext.Genres.Select(genre => new GenreDetails(
                GenreId: genre.Id,
                Name: genre.Name
            )).ToListAsync();

            return Results.Ok(genres);
        });

        // POST: Posting new Genres
        app.MapPost("/genre", async (CreateGenreDto genreNewDto, GameStoreContext dbContext) =>
        {
            Genre genre = new()
            {
                Name = genreNewDto.name
            };
            await dbContext.Genres.AddAsync(genre);
            await dbContext.SaveChangesAsync();

            return Results.Created();
        });

    }
}
