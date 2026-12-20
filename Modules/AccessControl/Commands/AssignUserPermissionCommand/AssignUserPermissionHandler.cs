using booking_app.Common.Database;
using booking_app.Common.Exceptions;
using booking_app.Common.Security;
using booking_app.Modules.AccessControl.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace booking_app.Modules.AccessControl.Commands.AssignUserPermissionCommand;

public sealed class AssignUserPermissionHandler(BookingDbContext context, ICurrentUserService currentUser)
    : IRequestHandler<AssignUserPermissionCommand, AssignUserPermissionResponse>
{
    public async Task<AssignUserPermissionResponse> Handle(
        AssignUserPermissionCommand command,
        CancellationToken cancellationToken)
    {
        var currentUserId = await currentUser.GetRequiredActiveUserIdAsync(cancellationToken);

        var permission = await context.Permissions
            .AsNoTracking()
            .FirstOrDefaultAsync(
                existing => existing.Id == command.PermissionId
                    && existing.IsActive
                    && existing.DeleteDate == null,
                cancellationToken);

        if (permission is null)
        {
            throw new KeyNotFoundException($"Permission with ID {command.PermissionId} was not found.");
        }

        var existingUserPermission = await context.UserPermissions
            .AsTracking()
            .FirstOrDefaultAsync(
                up => up.UserId == command.UserId && up.PermissionId == command.PermissionId,
                cancellationToken);

        if (existingUserPermission is not null)
        {
            if (existingUserPermission.DeleteDate == null && existingUserPermission.IsActive)
            {
                throw AlreadyExistsException.For<UserPermission>("user_id and permission_id");
            }

            existingUserPermission.IsGranted = command.IsGranted;
            existingUserPermission.IsActive = true;
            existingUserPermission.DeleteDate = null;
            existingUserPermission.DeleteBy = null;
            existingUserPermission.UpdateDate = DateTime.UtcNow;
            existingUserPermission.UpdateBy = currentUserId;
        }
        else
        {
            existingUserPermission = new UserPermission
            {
                UserId = command.UserId,
                PermissionId = command.PermissionId,
                IsGranted = command.IsGranted,
                CreateBy = currentUserId
            };

            await context.UserPermissions.AddAsync(existingUserPermission, cancellationToken);
        }

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.IsUniqueConstraintViolation())
        {
            throw AlreadyExistsException.For<UserPermission>("user_id and permission_id");
        }

        return new AssignUserPermissionResponse
        {
            UserId = existingUserPermission.UserId,
            PermissionId = existingUserPermission.PermissionId,
            PermissionCode = permission.Code,
            PermissionName = permission.Name,
            Module = permission.Module,
            IsGranted = existingUserPermission.IsGranted,
            IsActive = existingUserPermission.IsActive,
            CreateDate = existingUserPermission.CreateDate,
            CreateBy = existingUserPermission.CreateBy
        };
    }
}
