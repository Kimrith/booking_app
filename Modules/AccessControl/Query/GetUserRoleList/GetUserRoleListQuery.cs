using booking_app.Common.Result;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace booking_app.Modules.AccessControl.Query.GetUserRoleList;

public sealed class GetUserRoleListQuery
    : PagedRequest, IRequest<PagedResult<GetUserRoleListResponse>>
{
    [FromQuery(Name = "user_id")]
    public int? UserId { get; set; }

    [FromQuery(Name = "role_id")]
    public int? RoleId { get; set; }

    [FromQuery(Name = "search")]
    public string? Search { get; set; }
}
