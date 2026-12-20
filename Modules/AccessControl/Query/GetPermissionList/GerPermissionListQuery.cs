using booking_app.Common.Result;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace booking_app.Modules.AccessControl.Query.GetPermissionList;

public sealed class GetPermissionQuery
    : PagedRequest, IRequest<PagedResult<GetPermissionListResponse>>
{
    [FromQuery(Name = "search")]
    public string? Search { get; set; }
}