using booking_app.Common.Database;
using booking_app.Modules.Auth.Models;
using booking_app.Modules.Auth.Services;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace booking_app.Modules.Auth.Commands.LoginCommand;

public sealed class LoginHandler(
    BookingDbContext context,
    IPasswordHasher<User> passwordHasher,
    JwtTokenService tokenService)
    : IRequestHandler<LoginCommand, LoginResponse>
{
    private const string InvalidCredentialsMessage = "Invalid username/email or password.";

    public async Task<LoginResponse> Handle(LoginCommand command, CancellationToken cancellationToken)
    {
        var login = command.UsernameOrEmail.Trim();
        var loginAsEmail = login.ToLowerInvariant();

        var user = await context.Users
            .AsTracking()
            .FirstOrDefaultAsync(
                existing => existing.DeleteDate == null
                    && (existing.Username == login || existing.Email == loginAsEmail),
                cancellationToken);

        if (user is null)
        {
            throw new UnauthorizedAccessException(InvalidCredentialsMessage);
        }

        var verification = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, command.Password);
        if (verification == PasswordVerificationResult.Failed)
        {
            throw new UnauthorizedAccessException(InvalidCredentialsMessage);
        }

        if (!user.IsActive)
        {
            throw new UnauthorizedAccessException("User account is inactive.");
        }

        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = passwordHasher.HashPassword(user, command.Password);
        }

        user.LastLoginDate = DateTime.UtcNow;
        await context.SaveChangesAsync(cancellationToken);

        var roles = await context.UserRoles
            .AsNoTracking()
            .Where(userRole => userRole.UserId == user.Id
                && userRole.IsActive
                && userRole.DeleteDate == null)
            .Join(
                context.Roles.Where(role => role.IsActive && role.DeleteDate == null),
                userRole => userRole.RoleId,
                role => role.Id,
                (_, role) => role.Code)
            .Distinct()
            .ToListAsync(cancellationToken);

        var token = tokenService.CreateToken(user, roles);

        return new LoginResponse
        {
            AccessToken = token.Token,
            ExpiresIn = token.ExpiresIn,
            ExpiresAt = token.ExpiresAt,
            User = new LoginUserResponse
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Roles = roles
            }
        };
    }
}
