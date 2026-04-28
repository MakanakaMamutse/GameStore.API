using GameStore.API.Data;
using GameStore.API.DTOs;
using GameStore.API.EndPoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();

var connectionString = "Data Source=GameStore.db";
builder.Services.AddSqlite<GameStoreContext>(connectionString);

var app = builder.Build();


app.MapGamesEndpoints();

app.MigrateDB();

app.Run();
