using System.Security.Claims;
using booking_app.Common.Database;
using booking_app.Modules.Auth.Services;
using Microsoft.EntityFrameworkCore;

namespace booking_app.Common.Security;

public sealed class CurrentUserService(IHttpContextAccessor httpContextAccessor, BookingDbContext context)
    : ICurrentUserService
{
    private ClaimsPrincipal? Principal => httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    public int? UserId =>
        IsAuthenticated && int.TryParse(Principal!.FindFirst(AuthClaimTypes.UserId)?.Value, out var id)
            ? id
            : null;

    public string? Username => IsAuthenticated ? Principal!.FindFirst(AuthClaimTypes.Username)?.Value : null;

    public IReadOnlyList<string> Roles =>
        IsAuthenticated
            ? Principal!.FindAll(AuthClaimTypes.Role).Select(claim => claim.Value).ToList()
            : [];

    public int GetRequiredUserId()
    {
        return UserId ?? throw new UnauthorizedAccessException("You must be logged in to perform this action.");
    }

    public async Task<int> GetRequiredActiveUserIdAsync(CancellationToken cancellationToken = default)
    {
        var userId = GetRequiredUserId();

        var isActiveUser = await context.Users
            .AsNoTracking()
            .AnyAsync(
                existing => existing.Id == userId
                    && existing.IsActive
                    && existing.DeleteDate == null,
                cancellationToken);

        if (!isActiveUser)
        {
            throw new UnauthorizedAccessException("Current user account is inactive or no longer exists.");
        }

        return userId;
    }
}
