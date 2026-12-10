using System.Security.Claims;

namespace Eventer.Api.Services;

public static class ClaimsExtensions
{
    public static int GetUserId(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue(ClaimTypes.NameIdentifier)
                    ?? user.FindFirstValue("sub")
                    ?? user.FindFirstValue("nameid");
        return int.Parse(value ?? throw new InvalidOperationException("A tokenben nincs felhasználó-azonosító."));
    }
}