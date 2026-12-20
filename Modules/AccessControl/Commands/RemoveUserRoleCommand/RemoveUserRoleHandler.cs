using booking_app.Common.Database;
using booking_app.Common.Security;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace booking_app.Modules.AccessControl.Commands.RemoveUserRoleCommand;

public sealed class RemoveUserRoleHandler(BookingDbContext context, ICurrentUserService currentUser)
    : IRequestHandler<RemoveUserRoleCommand, RemoveUserRoleResponse?>
{
    public async Task<RemoveUserRoleResponse?> Handle(
        RemoveUserRoleCommand command,
        CancellationToken cancellationToken)
    {
        var currentUserId = await currentUser.GetRequiredActiveUserIdAsync(cancellationToken);

        var userRole = await context.UserRoles
            .AsTracking()
            .FirstOrDefaultAsync(
                ur => ur.UserId == command.UserId
                    && ur.RoleId == command.RoleId
                    && ur.DeleteDate == null,
                cancellationToken);

        if (userRole is null)
        {
            return null;
        }

        userRole.IsActive = false;
        userRole.DeleteDate = DateTime.UtcNow;
        userRole.DeleteBy = currentUserId;
        await context.SaveChangesAsync(cancellationToken);

        return new RemoveUserRoleResponse
        {
            UserId = userRole.UserId,
            RoleId = userRole.RoleId,
            IsActive = userRole.IsActive,
            DeleteDate = userRole.DeleteDate,
            DeleteBy = userRole.DeleteBy
        };
    }
}
