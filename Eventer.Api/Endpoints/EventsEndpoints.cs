using System.Linq.Expressions;
using System.Security.Claims;
using Eventer.Api.Dtos;
using Eventer.Api.Services;
using Eventer.Data;
using Eventer.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Eventer.Api.Endpoints;

public static class EventsEndpoints
{
    private static readonly Expression<Func<Event, EventDto>> ToDto = e => new EventDto(
        e.Id, e.CreatedBy, e.Title, e.Description, e.Location,
        e.StartDate, e.EndDate, e.MaxParticipants, e.NeedToApply, e.Status);

    // Azok az események, amiket a felhasználó láthat
    internal static IQueryable<Event> VisibleTo(AppDbContext db, int userId) =>
        db.Events.Where(e =>
            e.Status == "public"
            || e.CreatedBy == userId
            || db.UserEvents.Any(ue => ue.EventId == e.Id && ue.UserId == userId && ue.Status == "accepted"));

    // GET /events?q=&date=
    public static async Task<IResult> Search(string? q, DateOnly? date, AppDbContext db, ClaimsPrincipal user)
    {
        var query = VisibleTo(db, user.GetUserId());

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            query = query.Where(e => e.Title.Contains(term)
                || (e.Description != null && e.Description.Contains(term))
                || (e.Location != null && e.Location.Contains(term)));
        }

        if (date is not null)
        {
            var dayStart = date.Value.ToDateTime(TimeOnly.MinValue);
            var dayEnd = dayStart.AddDays(1);
            // azok az események, amelyek az adott napon zajlanak
            query = query.Where(e => e.StartDate < dayEnd && e.EndDate >= dayStart);
        }

        return Results.Ok(await query.OrderBy(e => e.StartDate).Select(ToDto).ToListAsync());
    }

    // GET /events/{id}
    public static async Task<IResult> GetById(int id, AppDbContext db, ClaimsPrincipal user)
    {
        var ev = await VisibleTo(db, user.GetUserId()).Where(e => e.Id == id).Select(ToDto).FirstOrDefaultAsync();
        return ev is null ? Results.NotFound() : Results.Ok(ev);
    }

    // POST /events
    public static async Task<IResult> Create(EventRequest req, AppDbContext db, ClaimsPrincipal user)
    {
        var errors = Validate(req);
        if (errors.Count > 0) return Results.ValidationProblem(errors);

        var ev = new Event { CreatedBy = user.GetUserId() };
        Apply(ev, req);
        db.Events.Add(ev);
        await db.SaveChangesAsync();

        var dto = await db.Events.Where(e => e.Id == ev.Id).Select(ToDto).FirstAsync();
        return Results.Created($"/events/{ev.Id}", dto);
    }

    // PUT /events/{id}
    public static async Task<IResult> Update(int id, EventRequest req, AppDbContext db, ClaimsPrincipal user, PermissionService perms)
    {
        var ev = await db.Events.FindAsync(id);
        if (ev is null) return Results.NotFound();
        if (!await perms.IsAdminAsync(user.GetUserId(), id)) return Results.Forbid();

        var errors = Validate(req);
        if (errors.Count > 0) return Results.ValidationProblem(errors);

        Apply(ev, req);
        await db.SaveChangesAsync();
        return Results.Ok(await db.Events.Where(e => e.Id == id).Select(ToDto).FirstAsync());
    }

    // DELETE /events/{id}
    public static async Task<IResult> Delete(int id, AppDbContext db, ClaimsPrincipal user, PermissionService perms)
    {
        var ev = await db.Events.FindAsync(id);
        if (ev is null) return Results.NotFound();
        if (!await perms.IsAdminAsync(user.GetUserId(), id)) return Results.Forbid();

        db.Events.Remove(ev);          // a kapcsolódó programok, feladatok stb. az ON DELETE CASCADE miatt törlődnek
        await db.SaveChangesAsync();
        return Results.NoContent();
    }

    private static void Apply(Event ev, EventRequest req)
    {
        ev.Title = req.Title.Trim();
        ev.Description = req.Description;
        ev.Location = req.Location;
        ev.StartDate = req.StartDate;
        ev.EndDate = req.EndDate;
        ev.MaxParticipants = req.MaxParticipants;
        ev.NeedToApply = req.NeedToApply;
        ev.Status = req.Status;
    }

    private static Dictionary<string, string[]> Validate(EventRequest req)
    {
        var errors = new Dictionary<string, string[]>();
        if (string.IsNullOrWhiteSpace(req.Title) || req.Title.Length > 255)
            errors["title"] = ["A cím kötelező, legfeljebb 255 karakter."];
        if (req.EndDate < req.StartDate)
            errors["endDate"] = ["A befejezés nem lehet a kezdés előtt."];
        if (req.MaxParticipants is <= 0)
            errors["maxParticipants"] = ["A létszám pozitív szám legyen."];
        if (req.Status is not ("public" or "private"))
            errors["status"] = ["A státusz 'public' vagy 'private' lehet."];
        return errors;
    }
}