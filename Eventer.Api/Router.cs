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

        api.MapGet("/events", EventsEndpoints.Search).WithTags("Events");
        api.MapGet("/events/{id:int}", EventsEndpoints.GetById).WithTags("Events");
        api.MapPost("/events", EventsEndpoints.Create).WithTags("Events");
        api.MapPut("/events/{id:int}", EventsEndpoints.Update).WithTags("Events");
        api.MapDelete("/events/{id:int}", EventsEndpoints.Delete).WithTags("Events");

        api.MapPost("/events/{id:int}/user/{userId:int}", AttendanceEndpoints.Add).WithTags("Attendance");
        api.MapDelete("/events/{id:int}/user/{userId:int}", AttendanceEndpoints.Remove).WithTags("Attendance");
        api.MapGet("/events/{id:int}/users", AttendanceEndpoints.List).WithTags("Attendance");
        api.MapGet("/events/{id:int}/user/{userId:int}", AttendanceEndpoints.GetState).WithTags("Attendance");
        api.MapPut("/events/{id:int}/user/{userId:int}", AttendanceEndpoints.SetStatus).WithTags("Attendance");

        api.MapGet("/events/{id:int}/programs", ProgramsEndpoints.GetByEvent).WithTags("Programs");
        api.MapGet("/programs/{id:int}", ProgramsEndpoints.GetById).WithTags("Programs");
        api.MapPost("/programs", ProgramsEndpoints.Create).WithTags("Programs");
        api.MapPut("/programs/{id:int}", ProgramsEndpoints.Update).WithTags("Programs");
        api.MapDelete("/programs/{id:int}", ProgramsEndpoints.Delete).WithTags("Programs");
    }
}