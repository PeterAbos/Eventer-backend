namespace Eventer.Api.Dtos;

public record SignInRequest(string Name, string Email, string Password, DateOnly BirthDate);
public record LogInRequest(string Email, string Password);
public record UserDto(int Id, string Name, string Email, DateOnly BirthDate);
public record AuthResponse(string Token, DateTime ExpiresAt, UserDto User);