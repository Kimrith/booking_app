using booking_app.Common.Database;
using booking_app.Common.Security;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace booking_app.Modules.AccessControl.Commands.UpdateUserPermissionCommand;

public sealed class UpdateUserPermissionHandler(BookingDbContext context, ICurrentUserService currentUser)
    : IRequestHandler<UpdateUserPermissionCommand, UpdateUserPermissionResponse?>
{
    public async Task<UpdateUserPermissionResponse?> Handle(
        UpdateUserPermissionCommand command,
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

        var permission = await context.Permissions
            .AsNoTracking()
            .FirstOrDefaultAsync(
                p => p.Id == command.PermissionId && p.DeleteDate == null,
                cancellationToken);

        if (permission is null)
        {
            return null;
        }

        userPermission.IsGranted = command.IsGranted;
        if (command.IsActive.HasValue)
        {
            userPermission.IsActive = command.IsActive.Value;
        }
        userPermission.UpdateDate = DateTime.UtcNow;
        userPermission.UpdateBy = currentUserId;

        await context.SaveChangesAsync(cancellationToken);

        return new UpdateUserPermissionResponse
        {
            UserId = userPermission.UserId,
            PermissionId = userPermission.PermissionId,
            PermissionCode = permission.Code,
            PermissionName = permission.Name,
            Module = permission.Module,
            IsGranted = userPermission.IsGranted,
            IsActive = userPermission.IsActive,
            UpdateDate = userPermission.UpdateDate,
            UpdateBy = userPermission.UpdateBy
        };
    }
}
