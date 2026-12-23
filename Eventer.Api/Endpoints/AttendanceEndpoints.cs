using System.Security.Claims;
using Eventer.Api.Dtos;
using Eventer.Api.Services;
using Eventer.Data;
using Eventer.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Eventer.Api.Endpoints;

public static class AttendanceEndpoints
{
    private static readonly string[] Statuses = ["pending", "accepted", "rejected"];

    // A számolt állapot: az elfogadottak jelentkezési idő szerinti sorrendjében az első X van bent.
    // Jóváhagyásos eseményen (NeedToApply) a limitet az elfogadásnál ellenőrizzük, ott nincs automatikus várólista.
    internal static Dictionary<int, (string State, int? Position)> Resolve(Event ev, IEnumerable<UserEvent> rows)
    {
        var result = new Dictionary<int, (string State, int? Position)>();
        var limit = ev.NeedToApply || ev.MaxParticipants is null ? int.MaxValue : ev.MaxParticipants.Value;
        var accepted = 0;

        foreach (var r in rows.OrderBy(r => r.AppliedAt).ThenBy(r => r.UserId))
        {
            if (r.Status == "accepted")
            {
                accepted++;
                if (accepted <= limit) result[r.UserId] = ("confirmed", null);
                else result[r.UserId] = ("waitlisted", accepted - limit);
            }
            else result[r.UserId] = (r.Status, null);   // pending vagy rejected
        }
        return result;
    }

    private static async Task<AttendeeStateDto?> StateOfAsync(AppDbContext db, Event ev, int userId)
    {
        var rows = await db.UserEvents.AsNoTracking().Where(ue => ue.EventId == ev.Id).ToListAsync();
        var states = Resolve(ev, rows);
        return states.TryGetValue(userId, out var s) ? new AttendeeStateDto(userId, s.State, s.Position) : null;
    }

    // Jóváhagyásos eseménynél: betelt-e (az elfogadottak száma elérte a limitet)
    private static async Task<bool> IsFullAsync(AppDbContext db, Event ev) =>
        ev.MaxParticipants is int max &&
        await db.UserEvents.CountAsync(ue => ue.EventId == ev.Id && ue.Status == "accepted") >= max;

    // POST /events/{id}/user/{userId}
    public static async Task<IResult> Add(int id, int userId, AppDbContext db, ClaimsPrincipal user, PermissionService perms)
    {
        var callerId = user.GetUserId();
        var ev = await db.Events.FindAsync(id);
        if (ev is null) return Results.NotFound();

        var self = callerId == userId;
        if (self)
        {
            if (ev.Status != "public") return Results.NotFound();   // privát eseményre csak felvétellel lehet bekerülni
            if (ev.EndDate < DateTime.Now)
                return Results.Problem(statusCode: 400, detail: "Lezajlott eseményre nem lehet jelentkezni.");
        }
        else
        {
            if (!await perms.HasAsync(callerId, id, "manage_attendees")) return Results.Forbid();
            if (!await db.Users.AnyAsync(u => u.Id == userId)) return Results.NotFound(new { message = "Nincs ilyen felhasználó." });
        }

        if (userId == ev.CreatedBy)
            return Results.Conflict(new { message = "A szervező nem lehet résztvevő." });
        if (await db.UserEvents.AnyAsync(ue => ue.EventId == id && ue.UserId == userId))
            return Results.Conflict(new { message = "Már szerepel az eseményen." });

        // saját jelentkezés jóváhagyásos eseményen: függőben; minden más: rögtön elfogadott
        var status = self && ev.NeedToApply ? "pending" : "accepted";

        if (status == "accepted" && ev.NeedToApply && await IsFullAsync(db, ev))
            return Results.Conflict(new { message = "Az esemény betelt." });

        db.UserEvents.Add(new UserEvent { UserId = userId, EventId = id, Status = status });
        await db.SaveChangesAsync();
        return Results.Ok(await StateOfAsync(db, ev, userId));
    }

    // DELETE /events/{id}/user/{userId}
    public static async Task<IResult> Remove(int id, int userId, AppDbContext db, ClaimsPrincipal user, PermissionService perms)
    {
        var callerId = user.GetUserId();
        if (callerId != userId && !await perms.HasAsync(callerId, id, "manage_attendees"))
            return Results.Forbid();

        var row = await db.UserEvents.FirstOrDefaultAsync(ue => ue.EventId == id && ue.UserId == userId);
        if (row is null) return Results.NotFound();

        db.UserEvents.Remove(row);   // a következő várólistás automatikusan előre lép
        await db.SaveChangesAsync();
        return Results.NoContent();
    }

    // GET /events/{id}/users?status=pending|confirmed|waitlisted|rejected
    public static async Task<IResult> List(int id, string? status, AppDbContext db, ClaimsPrincipal user, PermissionService perms)
    {
        var ev = await db.Events.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
        if (ev is null) return Results.NotFound();
        if (!await perms.HasAsync(user.GetUserId(), id, "manage_attendees")) return Results.Forbid();

        var rows = await db.UserEvents.AsNoTracking().Include(ue => ue.User)
            .Where(ue => ue.EventId == id).ToListAsync();
        var states = Resolve(ev, rows);

        var list = rows
            .Select(r => new AttendeeDto(r.UserId, r.User.Name, r.User.Email,
                states[r.UserId].State, states[r.UserId].Position, r.AppliedAt))
            .Where(a => string.IsNullOrEmpty(status) || a.State == status)
            .OrderBy(a => a.AppliedAt).ThenBy(a => a.UserId)
            .ToList();
        return Results.Ok(list);
    }

    // GET /events/{id}/user/{userId}
    public static async Task<IResult> GetState(int id, int userId, AppDbContext db, ClaimsPrincipal user, PermissionService perms)
    {
        var callerId = user.GetUserId();
        if (callerId != userId && !await perms.HasAsync(callerId, id, "manage_attendees"))
            return Results.Forbid();

        var ev = await db.Events.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
        if (ev is null) return Results.NotFound();

        var state = await StateOfAsync(db, ev, userId);
        return state is null ? Results.NotFound() : Results.Ok(state);
    }

    // PUT /events/{id}/user/{userId}
    public static async Task<IResult> SetStatus(int id, int userId, AttendeeStatusRequest req,
        AppDbContext db, ClaimsPrincipal user, PermissionService perms)
    {
        var ev = await db.Events.FindAsync(id);
        if (ev is null) return Results.NotFound();
        if (!await perms.HasAsync(user.GetUserId(), id, "manage_attendees")) return Results.Forbid();

        if (!Statuses.Contains(req.Status))
            return Results.ValidationProblem(new Dictionary<string, string[]>
            { ["status"] = ["Érvényes értékek: pending, accepted, rejected."] });

        var row = await db.UserEvents.FirstOrDefaultAsync(ue => ue.EventId == id && ue.UserId == userId);
        if (row is null) return Results.NotFound();   // új embert a POST-tal lehet felvenni

        if (req.Status == "accepted" && row.Status != "accepted" && ev.NeedToApply && await IsFullAsync(db, ev))
            return Results.Conflict(new { message = "Az esemény betelt." });

        row.Status = req.Status;
        await db.SaveChangesAsync();
        return Results.Ok(await StateOfAsync(db, ev, userId));
    }
}