using System.Security.Claims;
using PRM.Common.Exceptions;

namespace PRM.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static int GetCurrentUserId(this ClaimsPrincipal user)
    {
        var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
        {
            throw new BusinessValidationException("Invalid user session.");
        }

        return userId;
    }
}
