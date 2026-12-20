using booking_app.Common.Result;
using MediatR;

namespace booking_app.Modules.AccessControl.Query.GetRoleList;

public sealed class GetRoleListQuery
    : PagedRequest, IRequest<PagedResult<GetRoleListResponse>>
{
    public string? Search { get; set; }
}