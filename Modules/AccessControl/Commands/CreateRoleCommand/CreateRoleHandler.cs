using booking_app.Common.Database;
using booking_app.Common.Exceptions;
using booking_app.Common.Security;
using booking_app.Modules.AccessControl.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace booking_app.Modules.AccessControl.Commands.CreateRoleCommand;

public sealed class CreateRoleHandler : IRequestHandler<CreateRoleCommand, CreateRoleResponse>
{
    private readonly BookingDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public CreateRoleHandler(BookingDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<CreateRoleResponse> Handle(CreateRoleCommand command, CancellationToken cancellationToken)
    {
        var currentUserId = await _currentUser.GetRequiredActiveUserIdAsync(cancellationToken);
        var code = command.Code.Trim();
        var name = command.Name.Trim();
        var normalizedCode = code.ToUpperInvariant();
        var normalizedName = name.ToUpperInvariant();

        var duplicateExists = await _context.Roles
            .AsNoTracking()
            .AnyAsync(
                role => role.IsActive
                    && role.DeleteDate == null
                    && (role.Code.Trim().ToUpper() == normalizedCode
                        || role.Name.Trim().ToUpper() == normalizedName),
                cancellationToken);

        if (duplicateExists)
        {
            throw AlreadyExistsException.For<Role>("code or name");
        }

        var role = new Role
        {
            Code = code,
            Name = name,
            Description = string.IsNullOrWhiteSpace(command.Description)
                ? null
                : command.Description.Trim(),
            CreateBy = currentUserId,
        };

        await _context.Roles.AddAsync(role, cancellationToken);
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.IsUniqueConstraintViolation())
        {
            throw AlreadyExistsException.For<Role>("code or name");
        }

        return new CreateRoleResponse
        {
            Id = role.Id,
            Code = role.Code,
            Name = role.Name,
            Description = role.Description,
            IsActive = role.IsActive,
            CreateDate = role.CreateDate,
            CreateBy = role.CreateBy
        };
    }
}
