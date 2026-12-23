using System.Security.Claims;
using Eventer.Api.Dtos;
using Eventer.Api.Services;
using Eventer.Data;
using Microsoft.EntityFrameworkCore;
using ProgramEntity = Eventer.Data.Entities.Program;

namespace Eventer.Api.Endpoints;

public static class ProgramsEndpoints
{
    private static ProgramDto ToDto(ProgramEntity p) => new(p.Id, p.EventId, p.Title, p.Description,
        p.StartTime, p.EndTime, p.Location, p.MaxParticipants, p.NeedToApply);

    // GET /events/{id}/programs
    public static async Task<IResult> GetByEvent(int id, AppDbContext db, ClaimsPrincipal user)
    {
        if (!await EventsEndpoints.VisibleTo(db, user.GetUserId()).AnyAsync(e => e.Id == id))
            return Results.NotFound();

        var list = await db.Programs.AsNoTracking()
            .Where(p => p.EventId == id).OrderBy(p => p.StartTime).ToListAsync();
        return Results.Ok(list.Select(ToDto));
    }

    // GET /programs/{id}
    public static async Task<IResult> GetById(int id, AppDbContext db, ClaimsPrincipal user)
    {
        var p = await db.Programs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (p is null || !await EventsEndpoints.VisibleTo(db, user.GetUserId()).AnyAsync(e => e.Id == p.EventId))
            return Results.NotFound();
        return Results.Ok(ToDto(p));
    }

    // POST /programs
    public static async Task<IResult> Create(ProgramRequest req, AppDbContext db, ClaimsPrincipal user, PermissionService perms)
    {
        if (!await db.Events.AnyAsync(e => e.Id == req.EventId)) return Results.NotFound();
        if (!await perms.HasAsync(user.GetUserId(), req.EventId, "edit_program")) return Results.Forbid();

        var errors = Validate(req);
        if (errors.Count > 0) return Results.ValidationProblem(errors);

        var p = new ProgramEntity { EventId = req.EventId };
        Apply(p, req);
        db.Programs.Add(p);
        await db.SaveChangesAsync();
        return Results.Created($"/programs/{p.Id}", ToDto(p));
    }

    // PUT /programs/{id}
    public static async Task<IResult> Update(int id, ProgramRequest req, AppDbContext db, ClaimsPrincipal user, PermissionService perms)
    {
        var p = await db.Programs.FindAsync(id);
        if (p is null) return Results.NotFound();
        if (!await perms.HasAsync(user.GetUserId(), p.EventId, "edit_program")) return Results.Forbid();

        var errors = Validate(req);
        if (errors.Count > 0) return Results.ValidationProblem(errors);

        Apply(p, req);
        await db.SaveChangesAsync();
        return Results.Ok(ToDto(p));
    }

    // DELETE /programs/{id}
    public static async Task<IResult> Delete(int id, AppDbContext db, ClaimsPrincipal user, PermissionService perms)
    {
        var p = await db.Programs.FindAsync(id);
        if (p is null) return Results.NotFound();
        if (!await perms.HasAsync(user.GetUserId(), p.EventId, "edit_program")) return Results.Forbid();

        db.Programs.Remove(p);
        await db.SaveChangesAsync();
        return Results.NoContent();
    }

    private static void Apply(ProgramEntity p, ProgramRequest req)
    {
        p.Title = req.Title.Trim();
        p.Description = req.Description;
        p.StartTime = req.StartTime;
        p.EndTime = req.EndTime;
        p.Location = req.Location;
        p.MaxParticipants = req.MaxParticipants;
        p.NeedToApply = req.NeedToApply;
    }

    private static Dictionary<string, string[]> Validate(ProgramRequest req)
    {
        var errors = new Dictionary<string, string[]>();
        if (string.IsNullOrWhiteSpace(req.Title) || req.Title.Length > 255)
            errors["title"] = ["A cím kötelező, legfeljebb 255 karakter."];
        if (req.EndTime is not null && req.EndTime < req.StartTime)
            errors["endTime"] = ["A befejezés nem lehet a kezdés előtt."];
        if (req.MaxParticipants is <= 0)
            errors["maxParticipants"] = ["A létszám pozitív szám legyen."];
        return errors;
    }
}