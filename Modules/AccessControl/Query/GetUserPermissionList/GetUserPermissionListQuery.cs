using booking_app.Common.Result;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace booking_app.Modules.AccessControl.Query.GetUserPermissionList;

public sealed class GetUserPermissionListQuery
    : PagedRequest, IRequest<PagedResult<GetUserPermissionListResponse>>
{
    [FromQuery(Name = "user_id")]
    public int? UserId { get; set; }

    [FromQuery(Name = "permission_id")]
    public int? PermissionId { get; set; }

    [FromQuery(Name = "is_granted")]
    public bool? IsGranted { get; set; }

    [FromQuery(Name = "search")]
    public string? Search { get; set; }
}
