using booking_app.Modules.AccessControl.Query.GetUserPermissionList;
using MediatR;

namespace booking_app.Modules.AccessControl.Query.GetUserPermissionsByUserId;

public sealed record GetUserPermissionsByUserIdQuery(int UserId)
    : IRequest<IReadOnlyList<GetUserPermissionListResponse>>;
