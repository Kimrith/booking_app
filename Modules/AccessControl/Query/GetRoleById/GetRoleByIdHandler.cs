using booking_app.Common.Database;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace booking_app.Modules.AccessControl.Query.GetRoleById;

public sealed class GetRoleByIdHandler(BookingDbContext context)
    : IRequestHandler<GetRoleByIdQuery, GetRoleByIdResponse?>
{
    public async Task<GetRoleByIdResponse?> Handle(
        GetRoleByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await context.Roles
            .AsNoTracking()
            .Where(role => role.Id == request.Id && role.DeleteDate == null)
            .Select(role => new GetRoleByIdResponse
            {
                Id = role.Id,
                Code = role.Code,
                Name = role.Name,
                Description = role.Description,
                IsActive = role.IsActive,
                CreateDate = role.CreateDate,
                CreateBy = role.CreateBy,
                UpdateDate = role.UpdateDate,
                UpdateBy = role.UpdateBy,
                DeleteDate = role.DeleteDate,
                DeleteBy = role.DeleteBy
            })
            .FirstOrDefaultAsync(cancellationToken);
    }
}

