using GameStore.API.DTOs;
using GameStore.API.EndPoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();
var app = builder.Build();


app.MapGamesEndpoints();

app.Run();
