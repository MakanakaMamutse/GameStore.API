using GameStore.API.Data;
using GameStore.API.DTOs;
using GameStore.API.Models;

namespace GameStore.API.EndPoints;

public static class GamesEndpoints
{
    const string GetGameEndpointName = "GetGame";

    private static readonly List<GameDTO> games = [
        new (
        1,
        "The Legend of Zelda: Breath of the Wild",
        "Action-Adventure",
        59.99m,
        new DateOnly(2017, 3, 3)),
    new (
        2,
        "God of War",
        "Action-Adventure",
        49.99m,
        new DateOnly(2018, 4, 20)),
    new (
        3,
        "Red Dead Redemption 2",
        "Action-Adventure",
        39.99m,
        new DateOnly(2018, 10, 26)),
];

    public static void MapGamesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/games");

        // GET /games
        group.MapGet("/", () => games);

        // GET /games/{id}
        group.MapGet("/{id}", (int id) =>
        {
            var game = games.Find(game => game.Id == id);
            return game is null ? Results.NotFound() : Results.Ok(game);
        })
           .WithName(GetGameEndpointName);

        // POST /games
        // dbContext is injected by .NET's DI container — we never call new GameStoreContext() ourselves.
        // It's registered as Scoped, meaning each HTTP request gets its own instance.
        // This prevents the internal change tracker (an in-RAM list of modified objects) from getting
        // corrupted when multiple requests hit the API at the same time (which would happen with Singleton).

        group.MapPost("/", (CreateGameDTO newGame, GameStoreContext dbContext) =>
        {
            Game gameToAdd = new()
            {
                Name = newGame.Name,
                GenreId = newGame.GenreID,
                Price = newGame.Price,
                ReleaseDate = newGame.ReleaseDate
            };

            dbContext.Games.Add(gameToAdd);
            dbContext.SaveChanges();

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
        group.MapPut("/{id}", (int id, UpdateGameDTO updatedGame) =>
        {
            var index = games.FindIndex(game => game.Id == id);

            if (index == -1)
            {
                return Results.NotFound();
            }

            games[index] = new GameDTO(
                id,
                updatedGame.Name,
                updatedGame.Genre,
                updatedGame.Price,
                updatedGame.ReleaseDate
            );
            return Results.NoContent();
        });

        // DELETE /games/{id}
        group.MapDelete("/{id}", (int id) =>
        {
            games.RemoveAll(game => game.Id == id);
            return Results.NoContent();
        });

    }


}
