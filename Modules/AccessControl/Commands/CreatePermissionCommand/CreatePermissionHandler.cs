namespace booking_app.Modules.AccessControl.Commands.CreatePermissionCommand;

using booking_app.Common.Database;
using booking_app.Common.Exceptions;
using booking_app.Common.Security;
using booking_app.Modules.AccessControl.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

public class CreatePermissionHandler : IRequestHandler<CreatePermissionCommand, CreatePermissionResponse>
{
    private readonly BookingDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public CreatePermissionHandler(BookingDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<CreatePermissionResponse> Handle(CreatePermissionCommand cmd, CancellationToken ct)
    {
        var currentUserId = await _currentUser.GetRequiredActiveUserIdAsync(ct);
        var code = cmd.Code.Trim();
        var name = cmd.Name.Trim();
        var normalizedCode = code.ToUpperInvariant();
        var normalizedName = name.ToUpperInvariant();

        var duplicateExists = await _context.Permissions
            .AsNoTracking()
            .AnyAsync(
                permission => permission.IsActive
                    && permission.DeleteDate == null
                    && (permission.Code.Trim().ToUpper() == normalizedCode
                        || permission.Name.Trim().ToUpper() == normalizedName),
                ct);

        if (duplicateExists)
        {
            throw AlreadyExistsException.For<Permission>("code or name");
        }

        var permission = new Permission
        {
            Code = code,
            Name = name,
            Module = string.IsNullOrWhiteSpace(cmd.Module)
                ? null
                : cmd.Module.Trim(),
            Description = string.IsNullOrWhiteSpace(cmd.Description)
                ? null
                : cmd.Description.Trim(),
            CreateBy = currentUserId,
        };

        await _context.Permissions.AddAsync(permission, ct);
        try
        {
            await _context.SaveChangesAsync(ct);

        }
        catch (DbUpdateException exception) when (exception.IsUniqueConstraintViolation())
        {
            throw AlreadyExistsException.For<Permission>("code or name");
        }

        return new CreatePermissionResponse
        {
            Id = permission.Id,
            Code = permission.Code,
            Name = permission.Name,
            Module = permission.Module,
            Description = permission.Description,
            IsActive = permission.IsActive,
            CreateDate = permission.CreateDate,
            CreateBy = permission.CreateBy
        };
    }
}
