using Eventer.Data;
using Microsoft.EntityFrameworkCore;

namespace Eventer.Api;

public static class Router
{
    public static void Handle(WebApplication app)
    {
        // ideiglenes próba, később kiváltja a UsersEndpoints
        app.MapGet("/users", async (AppDbContext db) =>
        {
            var users = await db.Users
                .Select(u => new { u.Id, u.Name })   // sose add vissza a teljes entitást (jelszó-hash!)
                .ToListAsync();
            return Results.Ok(users);
        });
    }
}