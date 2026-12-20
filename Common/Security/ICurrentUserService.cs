namespace booking_app.Common.Security;

/// <summary>
/// Gives handlers access to the user who sent the current request (read from the JWT bearer token).
/// </summary>
public interface ICurrentUserService
{
    bool IsAuthenticated { get; }

    /// <summary>User ID from the token's "sub" claim, or null when the request is anonymous.</summary>
    int? UserId { get; }

    string? Username { get; }

    IReadOnlyList<string> Roles { get; }

    /// <summary>Returns the user ID or throws <see cref="UnauthorizedAccessException"/> when not logged in.</summary>
    int GetRequiredUserId();

    /// <summary>
    /// Returns the user ID after verifying the user still exists, is active, and is not soft-deleted.
    /// Throws <see cref="UnauthorizedAccessException"/> otherwise.
    /// </summary>
    Task<int> GetRequiredActiveUserIdAsync(CancellationToken cancellationToken = default);
}
