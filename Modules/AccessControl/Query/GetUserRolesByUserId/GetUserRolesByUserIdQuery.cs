using booking_app.Modules.AccessControl.Query.GetUserRoleList;
using MediatR;

namespace booking_app.Modules.AccessControl.Query.GetUserRolesByUserId;

public sealed record GetUserRolesByUserIdQuery(int UserId)
    : IRequest<IReadOnlyList<GetUserRoleListResponse>>;
