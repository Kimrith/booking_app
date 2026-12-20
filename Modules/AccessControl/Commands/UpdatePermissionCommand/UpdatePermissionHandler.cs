using booking_app.Common.Database;
using booking_app.Common.Exceptions;
using booking_app.Common.Security;
using booking_app.Modules.AccessControl.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace booking_app.Modules.AccessControl.Commands.UpdatePermissionCommand;

public sealed class UpdatePermissionHandler(BookingDbContext context, ICurrentUserService currentUser)
    : IRequestHandler<UpdatePermissionCommand, UpdatePermissionResponse?>
{
    public async Task<UpdatePermissionResponse?> Handle(
        UpdatePermissionCommand cmd,
        CancellationToken ct)
    {
        var currentUserId = await currentUser.GetRequiredActiveUserIdAsync(ct);

        var permission = await context.Permissions
            .AsTracking()
            .FirstOrDefaultAsync(
                existing => existing.Id == cmd.Id && existing.DeleteDate == null,
                ct);

        if (permission is null)
        {
            return null;
        }

        var code = cmd.Code.Trim();
        var name = cmd.Name.Trim();
        var normalizedCode = code.ToUpperInvariant();
        var normalizedName = name.ToUpperInvariant();

        var duplicateExists = await context.Permissions
            .AsNoTracking()
            .AnyAsync(
                existing => existing.Id != cmd.Id
                    && existing.DeleteDate == null
                    && (existing.Code.Trim().ToUpper() == normalizedCode
                        || (existing.IsActive && existing.Name.Trim().ToUpper() == normalizedName)),
                ct);

        if (duplicateExists)
        {
            throw AlreadyExistsException.For<Permission>("code or name");
        }

        permission.Code = code;
        permission.Name = name;
        permission.Module = string.IsNullOrWhiteSpace(cmd.Module)
            ? null
            : cmd.Module.Trim();
        permission.Description = string.IsNullOrWhiteSpace(cmd.Description)
            ? null
            : cmd.Description.Trim();
        if (cmd.IsActive.HasValue)
        {
            permission.IsActive = cmd.IsActive.Value;
        }
        permission.UpdateDate = DateTime.UtcNow;
        permission.UpdateBy = currentUserId;

        try
        {
            await context.SaveChangesAsync(ct);
        }
        catch (DbUpdateException exception) when (exception.IsUniqueConstraintViolation())
        {
            throw AlreadyExistsException.For<Permission>("code or name");
        }

        return new UpdatePermissionResponse
        {
            Id = permission.Id,
            Code = permission.Code,
            Name = permission.Name,
            Module = permission.Module,
            Description = permission.Description,
            IsActive = permission.IsActive,
            UpdateDate = permission.UpdateDate,
            UpdateBy = permission.UpdateBy
        };
    }
}
