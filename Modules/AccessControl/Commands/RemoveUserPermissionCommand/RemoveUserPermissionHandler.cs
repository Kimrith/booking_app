using booking_app.Common.Database;
using booking_app.Common.Security;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace booking_app.Modules.AccessControl.Commands.RemoveUserPermissionCommand;

public sealed class RemoveUserPermissionHandler(BookingDbContext context, ICurrentUserService currentUser)
    : IRequestHandler<RemoveUserPermissionCommand, RemoveUserPermissionResponse?>
{
    public async Task<RemoveUserPermissionResponse?> Handle(
        RemoveUserPermissionCommand command,
        CancellationToken cancellationToken)
    {
        var currentUserId = await currentUser.GetRequiredActiveUserIdAsync(cancellationToken);

        var userPermission = await context.UserPermissions
            .AsTracking()
            .FirstOrDefaultAsync(
                up => up.UserId == command.UserId
                    && up.PermissionId == command.PermissionId
                    && up.DeleteDate == null,
                cancellationToken);

        if (userPermission is null)
        {
            return null;
        }

        userPermission.IsActive = false;
        userPermission.DeleteDate = DateTime.UtcNow;
        userPermission.DeleteBy = currentUserId;
        await context.SaveChangesAsync(cancellationToken);

        return new RemoveUserPermissionResponse
        {
            UserId = userPermission.UserId,
            PermissionId = userPermission.PermissionId,
            IsGranted = userPermission.IsGranted,
            IsActive = userPermission.IsActive,
            DeleteDate = userPermission.DeleteDate,
            DeleteBy = userPermission.DeleteBy
        };
    }
}
