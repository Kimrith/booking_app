using System.Text.Json.Serialization;

namespace booking_app.Modules.AccessControl.Commands.AssignUserRoleCommand;

public sealed record AssignUserRoleResponse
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
}
