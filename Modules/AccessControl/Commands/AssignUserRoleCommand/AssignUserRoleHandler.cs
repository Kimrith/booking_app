using booking_app.Common.Database;
using booking_app.Common.Exceptions;
using booking_app.Common.Security;
using booking_app.Modules.AccessControl.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace booking_app.Modules.AccessControl.Commands.AssignUserRoleCommand;

public sealed class AssignUserRoleHandler(BookingDbContext context, ICurrentUserService currentUser)
    : IRequestHandler<AssignUserRoleCommand, AssignUserRoleResponse>
{
    public async Task<AssignUserRoleResponse> Handle(
        AssignUserRoleCommand command,
        CancellationToken cancellationToken)
    {
        var currentUserId = await currentUser.GetRequiredActiveUserIdAsync(cancellationToken);

        var role = await context.Roles
            .AsNoTracking()
            .FirstOrDefaultAsync(
                existing => existing.Id == command.RoleId
                    && existing.IsActive
                    && existing.DeleteDate == null,
                cancellationToken);

        if (role is null)
        {
            throw new KeyNotFoundException($"Role with ID {command.RoleId} was not found.");
        }

        var existingUserRole = await context.UserRoles
            .AsTracking()
            .FirstOrDefaultAsync(
                ur => ur.UserId == command.UserId && ur.RoleId == command.RoleId,
                cancellationToken);

        if (existingUserRole is not null)
        {
            if (existingUserRole.DeleteDate == null && existingUserRole.IsActive)
            {
                throw AlreadyExistsException.For<UserRole>("user_id and role_id");
            }

            existingUserRole.IsActive = true;
            existingUserRole.DeleteDate = null;
            existingUserRole.DeleteBy = null;
            existingUserRole.UpdateDate = DateTime.UtcNow;
            existingUserRole.UpdateBy = currentUserId;
        }
        else
        {
            existingUserRole = new UserRole
            {
                UserId = command.UserId,
                RoleId = command.RoleId,
                CreateBy = currentUserId
            };

            await context.UserRoles.AddAsync(existingUserRole, cancellationToken);
        }

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.IsUniqueConstraintViolation())
        {
            throw AlreadyExistsException.For<UserRole>("user_id and role_id");
        }

        return new AssignUserRoleResponse
        {
            UserId = existingUserRole.UserId,
            RoleId = existingUserRole.RoleId,
            RoleCode = role.Code,
            RoleName = role.Name,
            IsActive = existingUserRole.IsActive,
            CreateDate = existingUserRole.CreateDate,
            CreateBy = existingUserRole.CreateBy
        };
    }
}
