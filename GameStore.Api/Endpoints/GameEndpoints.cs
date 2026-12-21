using System;
using System.Runtime.InteropServices.Marshalling;
using GameStore.Api.Data;
using GameStore.Api.Dtos;
using GameStore.Api.Models;
using Microsoft.VisualBasic;

namespace GameStore.Api.Endpoints;

public static class GameEndpoints
{

    static private readonly List<GameDto> games =
    [
        new(1, "Street Fighter", "Fighting", 19.99m, new DateOnly(1992, 7, 15)),
        new(2, "MK4", "Fighting", 19.99m, new DateOnly(1992, 7, 15)),
        new(3, "NFS MW", "Racing", 19.99m, new DateOnly(2005, 11, 15))
    ];



    public static void MapGamesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/games");

        //GET
        group.MapGet("/", () => games);

        //GET BY ID
        group.MapGet("/{id}", (int id) =>
        {
            var game = games.Find(g => g.Id == id);

            return game is not null
                ? Results.Ok(game)
                : Results.NotFound();
        })
        .WithName("getGame");

        // POST: Create a new game
        app.MapPost("/postGame", (createGameDto newGame, GameStoreContext dbContext) =>
        {

            Game game = new()
            {
                Name = newGame.Name,
                GenreId = newGame.GenreId,
                Price = newGame.Price,
                ReleaseDate = newGame.ReleaseDate
            };

            dbContext.Games.Add(game); // just tell the ef core to keep the track of the update
            dbContext.SaveChanges(); // actually makes the changest to the database

            GameDetailsDto gameDto = new GameDetailsDto(
                game.Id,
                game.Name,
                game.GenreId,
                game.Price,
                game.ReleaseDate
            );

            Results.CreatedAtRoute("getGame", new { id = gameDto.Id }, gameDto);
        });



        // UPDATE GAME WITH SPECIFIC ID
        app.MapPut("/updateGame/{id}", (int id, UpdateGameDto updatedGame) =>
        {
            var index = games.FindIndex(g => g.Id == id);

            if (index == -1)
            {
                return Results.NotFound();
            }

            games[index] = new GameDto(
                id,
                updatedGame.Name,
                updatedGame.Genre,
                updatedGame.Price,
                updatedGame.ReleaseDate
            );

            return Results.NoContent();
        });


        //DELETE: DELETE ALL GAMES
        app.MapDelete("/delete", () =>
        {
            games.Clear();
            return Results.Ok();

        });


        //DELETE - DELETE GAME WITH SPECIFIC ID
        app.MapDelete("/delete/{id}", (int id) =>
        {
            var index = games.FindIndex(g => g.Id == id);

            if (index == -1)
            {
                return Results.NotFound();
            }

            games.RemoveAt(index);

            return Results.Ok();
        });

    }
}
