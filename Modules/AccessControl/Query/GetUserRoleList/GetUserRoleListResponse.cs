using System.Text.Json.Serialization;

namespace booking_app.Modules.AccessControl.Query.GetUserRoleList;

public sealed record GetUserRoleListResponse
{
    [JsonPropertyName("user_id")]
    public int UserId { get; init; }

    [JsonPropertyName("role_id")]
    public int RoleId { get; init; }

    [JsonPropertyName("role_code")]
    public string RoleCode { get; init; } = string.Empty;

    [JsonPropertyName("role_name")]
    public string RoleName { get; init; } = string.Empty;

    [JsonPropertyName("is_active")]
    public bool IsActive { get; init; }

    [JsonPropertyName("create_date")]
    public DateTime CreateDate { get; init; }

    [JsonPropertyName("create_by")]
    public int? CreateBy { get; init; }

    [JsonPropertyName("update_date")]
    public DateTime? UpdateDate { get; init; }

    [JsonPropertyName("update_by")]
    public int? UpdateBy { get; init; }

    [JsonPropertyName("delete_date")]
    public DateTime? DeleteDate { get; init; }

    [JsonPropertyName("delete_by")]
    public int? DeleteBy { get; init; }
}
