namespace Eventer.Api.Dtos;

public record EventDto(
    int Id, int CreatedBy, string Title, string? Description, string? Location,
    DateTime StartDate, DateTime EndDate, int? MaxParticipants, bool NeedToApply, string Status);

public record EventRequest(
    string Title, string? Description, string? Location,
    DateTime StartDate, DateTime EndDate, int? MaxParticipants, bool NeedToApply, string Status);