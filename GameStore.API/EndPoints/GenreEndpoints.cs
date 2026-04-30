using System;
using GameStore.API.Data;
using GameStore.API.DTOs;
using Microsoft.EntityFrameworkCore;

namespace GameStore.API.EndPoints;

public static class GenreEndpoints
{
    public static void MapGenreEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/genres");
        group.MapGet("/", async (GameStoreContext db) =>
        await db.Genres
                .Select(genre => new GenreDTO(genre.Id, genre.Name))
                .AsNoTracking()
                .ToListAsync()
                );  
    }

}
