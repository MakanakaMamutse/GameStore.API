using GameStore.API.Data;
using GameStore.API.DTOs;
using GameStore.API.EndPoints;
using GameStore.API.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();

builder.AddGameStoreDB();

var app = builder.Build();


app.MapGamesEndpoints();
app.MapGenreEndpoints();

app.MigrateDB();

app.Run();
