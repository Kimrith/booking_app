using booking_app.Common.Database;
using booking_app.Modules.AccessControl.Query.GetUserPermissionList;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace booking_app.Modules.AccessControl.Query.GetUserPermissionsByUserId;

public sealed class GetUserPermissionsByUserIdHandler(BookingDbContext context)
    : IRequestHandler<GetUserPermissionsByUserIdQuery, IReadOnlyList<GetUserPermissionListResponse>>
{
    public async Task<IReadOnlyList<GetUserPermissionListResponse>> Handle(
        GetUserPermissionsByUserIdQuery query,
        CancellationToken cancellationToken)
    {
        return await (
            from userPermission in context.UserPermissions.AsNoTracking()
            join permission in context.Permissions.AsNoTracking()
                on userPermission.PermissionId equals permission.Id
            where userPermission.UserId == query.UserId
                && userPermission.DeleteDate == null
                && permission.DeleteDate == null
            orderby userPermission.PermissionId
            select new GetUserPermissionListResponse
            {
                UserId = userPermission.UserId,
                PermissionId = userPermission.PermissionId,
                PermissionCode = permission.Code,
                PermissionName = permission.Name,
                Module = permission.Module,
                IsGranted = userPermission.IsGranted,
                IsActive = userPermission.IsActive,
                CreateDate = userPermission.CreateDate,
                CreateBy = userPermission.CreateBy,
                UpdateDate = userPermission.UpdateDate,
                UpdateBy = userPermission.UpdateBy,
                DeleteDate = userPermission.DeleteDate,
                DeleteBy = userPermission.DeleteBy
            })
            .ToListAsync(cancellationToken);
    }
}
