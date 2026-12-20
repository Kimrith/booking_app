using booking_app.Common.Database;
using booking_app.Modules.AccessControl.Query.GetUserRoleList;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace booking_app.Modules.AccessControl.Query.GetUserRolesByUserId;

public sealed class GetUserRolesByUserIdHandler(BookingDbContext context)
    : IRequestHandler<GetUserRolesByUserIdQuery, IReadOnlyList<GetUserRoleListResponse>>
{
    public async Task<IReadOnlyList<GetUserRoleListResponse>> Handle(
        GetUserRolesByUserIdQuery query,
        CancellationToken cancellationToken)
    {
        return await (
            from userRole in context.UserRoles.AsNoTracking()
            join role in context.Roles.AsNoTracking() on userRole.RoleId equals role.Id
            where userRole.UserId == query.UserId
                && userRole.DeleteDate == null
                && role.DeleteDate == null
            orderby userRole.RoleId
            select new GetUserRoleListResponse
            {
                UserId = userRole.UserId,
                RoleId = userRole.RoleId,
                RoleCode = role.Code,
                RoleName = role.Name,
                IsActive = userRole.IsActive,
                CreateDate = userRole.CreateDate,
                CreateBy = userRole.CreateBy,
                UpdateDate = userRole.UpdateDate,
                UpdateBy = userRole.UpdateBy,
                DeleteDate = userRole.DeleteDate,
                DeleteBy = userRole.DeleteBy
            })
            .ToListAsync(cancellationToken);
    }
}
