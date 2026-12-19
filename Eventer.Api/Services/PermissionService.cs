using Eventer.Data;
using Microsoft.EntityFrameworkCore;

namespace Eventer.Api.Services;

public class PermissionService
{
    private readonly AppDbContext _db;
    public PermissionService(AppDbContext db) => _db = db;

    public Task<bool> IsAdminAsync(int userId, int eventId) =>
        _db.Events.AnyAsync(e => e.Id == eventId && e.CreatedBy == userId);

    // code: pl. "manage_tasks", "send_notifications", "edit_program"
    public async Task<bool> HasAsync(int userId, int eventId, string code)
    {
        var count = await _db.Database.SqlQuery<long>($@"
            SELECT COUNT(*) AS `Value`
            FROM user_event_effective_permission v
            JOIN permissions p ON p.id = v.permission_id
            WHERE v.user_id = {userId} AND v.event_id = {eventId} AND p.code = {code}")
            .SingleAsync();
        return count > 0;
    }
}