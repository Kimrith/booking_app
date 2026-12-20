using booking_app.Common.Database;
using booking_app.Common.Exceptions;
using booking_app.Common.Security;
using booking_app.Modules.AccessControl.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace booking_app.Modules.AccessControl.Commands.UpdateRoleCommand;

public sealed class UpdateRoleHandler(BookingDbContext context, ICurrentUserService currentUser)
    : IRequestHandler<UpdateRoleCommand, UpdateRoleResponse?>
{
    public async Task<UpdateRoleResponse?> Handle(
        UpdateRoleCommand command,
        CancellationToken cancellationToken)
    {
        var currentUserId = await currentUser.GetRequiredActiveUserIdAsync(cancellationToken);

        var role = await context.Roles
            .AsTracking()
            .FirstOrDefaultAsync(
                existing => existing.Id == command.Id && existing.DeleteDate == null,
                cancellationToken);

        if (role is null)
        {
            return null;
        }

        var code = command.Code.Trim();
        var name = command.Name.Trim();
        var normalizedCode = code.ToUpperInvariant();
        var normalizedName = name.ToUpperInvariant();

        var duplicateExists = await context.Roles
            .AsNoTracking()
            .AnyAsync(
                existing => existing.Id != command.Id
                    && existing.DeleteDate == null
                    && (existing.Code.Trim().ToUpper() == normalizedCode
                        || (existing.IsActive && existing.Name.Trim().ToUpper() == normalizedName)),
                cancellationToken);

        if (duplicateExists)
        {
            throw AlreadyExistsException.For<Role>("code or name");
        }

        role.Code = code;
        role.Name = name;
        role.Description = string.IsNullOrWhiteSpace(command.Description)
            ? null
            : command.Description.Trim();
        if (command.IsActive.HasValue)
        {
            role.IsActive = command.IsActive.Value;
        }
        role.UpdateDate = DateTime.UtcNow;
        role.UpdateBy = currentUserId;

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.IsUniqueConstraintViolation())
        {
            throw AlreadyExistsException.For<Role>("code or name");
        }

        return new UpdateRoleResponse
        {
            Id = role.Id,
            Code = role.Code,
            Name = role.Name,
            Description = role.Description,
            IsActive = role.IsActive,
            UpdateDate = role.UpdateDate,
            UpdateBy = role.UpdateBy
        };
    }
}
