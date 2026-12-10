using Eventer.Api.Dtos;
using Eventer.Api.Services;
using Eventer.Data;
using Eventer.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Net.Mail;

namespace Eventer.Api.Endpoints;

public static class AuthEndpoints
{
    // POST /auth/signin  (regisztráció)
    public static async Task<IResult> SignIn(SignInRequest req, AppDbContext db)
    {
        var name = req.Name?.Trim() ?? "";
        var email = req.Email?.Trim().ToLowerInvariant() ?? "";

        var errors = new Dictionary<string, string[]>();
        if (name.Length < 2 || name.Length > 255)
            errors["name"] = ["A név legyen 2 és 255 karakter között."];
        if (email.Length > 255 || !MailAddress.TryCreate(email, out _))
            errors["email"] = ["Érvénytelen e-mail cím."];
        if ((req.Password?.Length ?? 0) < 8)
            errors["password"] = ["A jelszó legalább 8 karakter legyen."];
        if (req.BirthDate.Year < 1900 || req.BirthDate > DateOnly.FromDateTime(DateTime.UtcNow))
            errors["birthDate"] = ["Érvénytelen születési dátum."];
        if (errors.Count > 0)
            return Results.ValidationProblem(errors);

        if (await db.Users.AnyAsync(u => u.Email == email))
            return Results.Conflict(new { message = "Ezzel az e-mail címmel már van regisztráció." });

        var user = new User
        {
            Name = name,
            Email = email,
            PasswordHash = PasswordHasher.Hash(req.Password!),
            BirthDate = req.BirthDate
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();

        return Results.Created($"/users/{user.Id}",
            new UserDto(user.Id, user.Name, user.Email, user.BirthDate));
    }

    // POST /auth/login
    public static async Task<IResult> LogIn(LogInRequest req, AppDbContext db, TokenService tokens)
    {
        var email = req.Email?.Trim().ToLowerInvariant() ?? "";
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email);

        // ugyanaz az üzenet, ha nincs ilyen e-mail és ha rossz a jelszó
        if (user is null || string.IsNullOrEmpty(req.Password)
            || !PasswordHasher.Verify(req.Password, user.PasswordHash))
            return Results.Problem(statusCode: 401, detail: "Hibás e-mail cím vagy jelszó.");

        var (token, expiresAt) = tokens.Create(user.Id);
        return Results.Ok(new AuthResponse(token, expiresAt,
            new UserDto(user.Id, user.Name, user.Email, user.BirthDate)));
    }
}