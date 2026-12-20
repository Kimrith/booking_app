using booking_app.Common.Database;
using booking_app.Common.Security;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace booking_app.Modules.AccessControl.Commands.DeleteRoleCommand;

public sealed class DeleteRoleHandler(BookingDbContext context, ICurrentUserService currentUser)
    : IRequestHandler<DeleteRoleCommand, DeleteRoleResponse?>
{
    public async Task<DeleteRoleResponse?> Handle(
        DeleteRoleCommand command,
        CancellationToken cancellationToken)
    {
        var currentUserId = await currentUser.GetRequiredActiveUserIdAsync(cancellationToken);

        var role = await context.Roles
            .AsTracking()
            .FirstOrDefaultAsync(
                role => role.Id == command.Id && role.DeleteDate == null,
                cancellationToken);

        if (role is null)
        {
            return null;
        }

        role.IsActive = false;
        role.DeleteDate = DateTime.UtcNow;
        role.DeleteBy = currentUserId;
        await context.SaveChangesAsync(cancellationToken);

        return new DeleteRoleResponse
        {
            Id = role.Id,
            Code = role.Code,
            Name = role.Name,
            IsActive = role.IsActive,
            DeleteDate = role.DeleteDate,
            DeleteBy = role.DeleteBy
        };
    }
}
