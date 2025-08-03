using System;
using GameStore.Api.Data;
using GameStore.Api.Dtos;
using GameStore.Api.Entities;
using GameStore.Api.Mapping;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Endpoints;

public static class GamesEndpoints
{
    const string GetGameEndpointName = "GET Game";

    public static RouteGroupBuilder MapGamesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("games");
        // GET /games
        group.MapGet("/", async (GameStoreContext dbContext) =>
            await dbContext.Games
                     .Include(game => game.Genre)
                     .Select(game => game.ToGameSummaryDto())
                     .AsNoTracking()
                     .ToListAsync());

        //GET /games/{id}
        group.MapGet("/{id}", async (int id, GameStoreContext dbContex) =>
            {
                Game? game = await dbContex.Games.FindAsync(id);
                return game is null ?
                    Results.NotFound() : Results.Ok(game.ToGameDetailsDto());
            })
        .WithName(GetGameEndpointName);


        //POST game
        group.MapPost("/", async (CreateGameDto newgame, GameStoreContext dbcontext) =>
        {
            Game game = newgame.ToEntity();
           
            dbcontext.Games.Add(game);
            await dbcontext.SaveChangesAsync();

            return Results.CreatedAtRoute(GetGameEndpointName,
                new { id = game.Id },
                game.ToGameDetailsDto());
        })
        .WithParameterValidation();

        //PUT /games/{id}
        group.MapPut("/{id}", async (int id, UpdateGameDto updatedGame, GameStoreContext dbContext) =>
        {
            var exitingGame = await dbContext.Games.FindAsync(id);

            if (exitingGame == null)
            {
                return Results.NotFound();
            }

            dbContext.Entry(exitingGame)
                     .CurrentValues
                     .SetValues(updatedGame.ToEntity(id));

            await dbContext.SaveChangesAsync();

            return Results.NoContent();
        });

        //DELETE games/{id}
        group.MapDelete("/{id}", async (int id, GameStoreContext dbContext) =>
        {
            await dbContext.Games
                     .Where(game => game.Id == id)
                     .ExecuteDeleteAsync();

            return Results.NoContent();
        });
        return group;
    }
}
