using booking_app.Common.Database;
using booking_app.Modules.AccessControl.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace booking_app.Modules.AccessControl.Query.GetPemissionById;

public sealed class GetPermissionByIdHandler(BookingDbContext context)
    : IRequestHandler<GetPermissionByIdQuery, GetPermissionByIdResponse?>
{
    public async Task<GetPermissionByIdResponse?> Handle(GetPermissionByIdQuery request, CancellationToken ct)
    {
        return await context.Permissions
            .AsNoTracking()
            .Where(permission => permission.Id == request.Id && permission.DeleteDate == null)
            .Select(permission => new GetPermissionByIdResponse
            {
                Id = permission.Id,
                Code = permission.Code,
                Name = permission.Name,
                Module = permission.Module,
                Description = permission.Description,
                IsActive = permission.IsActive,
                CreateDate = permission.CreateDate,
                CreateBy = permission.CreateBy,
                UpdateDate = permission.UpdateDate,
                UpdateBy = permission.UpdateBy,
                DeleteDate = permission.DeleteDate,
                DeleteBy = permission.DeleteBy
            })
            .FirstOrDefaultAsync(ct);
    }
}
