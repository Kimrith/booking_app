using booking_app.Common.Database;
using booking_app.Common.Security;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace booking_app.Modules.AccessControl.Commands.DeletePermissionCommand;

public sealed class DeletePermissionHandler(BookingDbContext context, ICurrentUserService currentUser)
    : IRequestHandler<DeletePermissionCommand, DeletePermissionResponse?>
{
    public async Task<DeletePermissionResponse?> Handle(
        DeletePermissionCommand command,
        CancellationToken cancellationToken)
    {
        var currentUserId = await currentUser.GetRequiredActiveUserIdAsync(cancellationToken);

        var permission = await context.Permissions
            .AsTracking()
            .FirstOrDefaultAsync(
                existing => existing.Id == command.Id && existing.DeleteDate == null,
                cancellationToken);

        if (permission is null)
        {
            return null;
        }

        permission.IsActive = false;
        permission.DeleteDate = DateTime.UtcNow;
        permission.DeleteBy = currentUserId;
        await context.SaveChangesAsync(cancellationToken);

        return new DeletePermissionResponse
        {
            Id = permission.Id,
            Code = permission.Code,
            Name = permission.Name,
            Module = permission.Module,
            IsActive = permission.IsActive,
            DeleteDate = permission.DeleteDate,
            DeleteBy = permission.DeleteBy
        };
    }
}
