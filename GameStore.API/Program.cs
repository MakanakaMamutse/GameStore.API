using GameStore.API.DTOs;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

List<GameDTO> games = [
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

const string GetGameEndpointName = "GetGame";

// GET /games - Get all games
app.MapGet("/games", () => games);

// GET /games/{id} - Get a game by ID
app.MapGet("/games/{id}", (int id) =>
{
    var game = games.Find(game => game.Id == id);
    return game is null ? Results.NotFound() : Results.Ok(game);
})
   .WithName(GetGameEndpointName);


// POST /games - Add a new game
app.MapPost("/games", (CreateGameDTO newGame) => {
    int newId = games.Max(game => game.Id) + 1;
    GameDTO gameToAdd = new (
        newId,
        newGame.Name,
        newGame.Genre,
        newGame.Price,
        newGame.ReleaseDate
    );
    games.Add(gameToAdd);
    return Results.CreatedAtRoute(GetGameEndpointName, new { id = newId }, gameToAdd);
});

// PUT /games/{id} - Update an existing game
app.MapPut("/games/{id}", (int id, UpdateGameDTO updatedGame) => {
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

// DELETE /games/{id} - Delete a game
app.MapDelete("/games/{id}", (int id) => {
    games.RemoveAll(game => game.Id == id);
    return Results.NoContent();
});

app.Run();
