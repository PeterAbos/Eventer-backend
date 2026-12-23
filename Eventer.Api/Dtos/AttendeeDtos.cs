namespace Eventer.Api.Dtos;

// State: pending | confirmed | waitlisted | rejected
public record AttendeeDto(int UserId, string Name, string Email, string State, int? WaitlistPosition, DateTime AppliedAt);
public record AttendeeStateDto(int UserId, string State, int? WaitlistPosition);
public record AttendeeStatusRequest(string Status);   // pending | accepted | rejected