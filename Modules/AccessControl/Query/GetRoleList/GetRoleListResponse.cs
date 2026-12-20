
namespace booking_app.Modules.AccessControl.Query.GetRoleList;

public sealed record GetRoleListResponse(
    int Id,
    string Code,
    string Name,
    string? Description,
    bool IsActive,
    DateTime CreateDate,
    int? CreateBy,
    DateTime? UpdateDate,
    int? UpdateBy,
    DateTime? DeleteDate,
    int? DeleteBy
);
