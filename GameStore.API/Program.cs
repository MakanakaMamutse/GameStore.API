using GameStore.API.Data;
using GameStore.API.DTOs;
using GameStore.API.EndPoints;
using GameStore.API.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();

var connectionString = "Data Source=GameStore.db";
builder.Services.AddSqlite<GameStoreContext>(
    connectionString,
    optionsAction: options => options.UseSeeding((context, _) =>
    {
        if (!context.Set<Genre>().Any())
        {
            context.Set<Genre>().AddRange(
                new Genre { Name = "Action" },
                new Genre { Name = "Adventure" },
                new Genre { Name = "RPG" },
                new Genre { Name = "Strategy" },
                new Genre { Name = "Sports" }
            );
            context.SaveChanges();
        }
    })
);

var app = builder.Build();


app.MapGamesEndpoints();

app.MigrateDB();

app.Run();
