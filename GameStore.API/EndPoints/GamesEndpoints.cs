using GameStore.API.Data;
using GameStore.API.DTOs;
using GameStore.API.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.API.EndPoints;

public static class GamesEndpoints
{
    const string GetGameEndpointName = "GetGame";

    public static void MapGamesEndpoints(this WebApplication app)
    {
        // GameStoreContext is our DB connection — registered as Scoped in Program.cs via AddSqlite<GameStoreContext>().
        // Scoped means .NET creates one instance per HTTP request and injects it automatically into each endpoint.
        // We never call new GameStoreContext() ourselves — the DI container handles it.
        var group = app.MapGroup("/games");

        // GET /games
        // .Include() JOINs the Genres table so game.Genre isn't null — EF doesn't load related tables by default.
        // .AsNoTracking() skips the change tracker since we're only reading — no point tracking objects we won't modify.
        // .ToListAsync() is what actually fires the SQL query — async so the thread is freed while the DB responds.
        group.MapGet("/", async (GameStoreContext dbContext) =>
        await dbContext.Games
            .Include(game => game.Genre)
            .Select(game => new GameSummaryDTO(
                game.Id,
                game.Name,
                game.Genre!.Name,
                game.Price,
                game.ReleaseDate
            ))
            .AsNoTracking()
            .ToListAsync());

        // GET /games/{id}
        // FindAsync hits the real DB — async so the thread isn't blocked waiting for the DB to respond.
        // We return a GameDetailsDTO instead of the raw Game model to control exactly what the API exposes.
        group.MapGet("/{id}", async (int id, GameStoreContext dbContext) =>
        {
            var game = await dbContext.Games.FindAsync(id);
            return game is null ? Results.NotFound() : Results.Ok(

                new GameDetailsDTO(
                    game.Id,
                    game.Name,
                    game.GenreId,
                    game.Price,
                    game.ReleaseDate
                )
            );
        })
           .WithName(GetGameEndpointName);

        // POST /games
        // newGame comes from the request body (JSON). dbContext is injected by the DI container — not passed by us.
        // SaveChangesAsync is async — releases the thread while the DB writes the new row to disk.
        // After saving, EF populates gameToAdd.Id with the auto-generated DB id, which we use in CreatedAtRoute.
        group.MapPost("/", async (CreateGameDTO newGame, GameStoreContext dbContext) =>
        {
            Game gameToAdd = new()
            {
                Name = newGame.Name,
                GenreId = newGame.GenreID,
                Price = newGame.Price,
                ReleaseDate = newGame.ReleaseDate
            };

            dbContext.Games.Add(gameToAdd);
            await dbContext.SaveChangesAsync();

            GameDetailsDTO gameDTO = new(
                gameToAdd.Id,
                gameToAdd.Name,
                gameToAdd.GenreId,
                gameToAdd.Price,
                gameToAdd.ReleaseDate
            );

            return Results.CreatedAtRoute(GetGameEndpointName, new { id = gameDTO.Id }, gameDTO);
        });

        // PUT /games/{id}
        // FindAsync fetches the existing row — EF tracks it so when we modify properties and call SaveChangesAsync,
        // EF knows what changed and only updates those columns.
        group.MapPut("/{id}", async (int id, UpdateGameDTO updatedGame, GameStoreContext dbContext) =>
        {
            var existingGame = await dbContext.Games.FindAsync(id);

            if (existingGame is null)
            {
                return Results.NotFound();
            }

            existingGame.Name = updatedGame.Name;
            existingGame.GenreId = updatedGame.GenreID;
            existingGame.Price = updatedGame.Price;
            existingGame.ReleaseDate = updatedGame.ReleaseDate;

            await dbContext.SaveChangesAsync();
            return Results.NoContent();
        });

        // DELETE /games/{id}
        // ExecuteDeleteAsync is a bulk deletion — it sends a single DELETE SQL statement directly to the DB
        // without loading the entity into memory first. Faster and cheaper than FindAsync + Remove + SaveChanges.
        group.MapDelete("/{id}", async (int id, GameStoreContext dbContext) =>
        {
            await dbContext.Games.Where(game => game.Id == id).ExecuteDeleteAsync();
            return Results.NoContent();
        });

    }


}
