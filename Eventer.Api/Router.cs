using Eventer.Api.Endpoints;
using Eventer.Data;
using Microsoft.EntityFrameworkCore;

namespace Eventer.Api;

public static class Router
{
    public static void Handle(WebApplication app)
    {
        var auth = app.MapGroup("/auth").WithTags("Auth");
        auth.MapPost("/signin", AuthEndpoints.SignIn);
        auth.MapPost("/login", AuthEndpoints.LogIn);

        var api = app.MapGroup("").RequireAuthorization();

        // ideiglenes: ezzel tesztelheted, hogy a token tényleg működik
        api.MapGet("/users", async (AppDbContext db) =>
            Results.Ok(await db.Users.Select(u => new { u.Id, u.Name }).ToListAsync()))
            .WithTags("Users");
    }
}