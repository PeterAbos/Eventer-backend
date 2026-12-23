namespace Eventer.Api.Dtos;

public record ProgramDto(int Id, int EventId, string Title, string? Description,
    DateTime StartTime, DateTime? EndTime, string? Location, int? MaxParticipants, bool NeedToApply);

// PUT-nál az EventId-t figyelmen kívül hagyjuk: programot nem lehet másik eseményre áttenni
public record ProgramRequest(int EventId, string Title, string? Description,
    DateTime StartTime, DateTime? EndTime, string? Location, int? MaxParticipants, bool NeedToApply);