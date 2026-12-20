using booking_app.Common.Database;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace booking_app.Modules.Auth.Query.GetCurrentUser;

public sealed class GetCurrentUserHandler(BookingDbContext context)
    : IRequestHandler<GetCurrentUserQuery, GetCurrentUserResponse?>
{
    public async Task<GetCurrentUserResponse?> Handle(GetCurrentUserQuery query, CancellationToken cancellationToken)
    {
        var user = await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(
                existing => existing.Id == query.UserId && existing.DeleteDate == null,
                cancellationToken);

        if (user is null)
        {
            return null;
        }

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

        return new GetCurrentUserResponse
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            PhoneNumber = user.PhoneNumber,
            IsActive = user.IsActive,
            LastLoginDate = user.LastLoginDate,
            CreateDate = user.CreateDate,
            Roles = roles
        };
    }
}
