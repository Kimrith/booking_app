using System.Text.Json.Serialization;

namespace booking_app.Modules.AccessControl.Commands.UpdateUserPermissionCommand;

public sealed record UpdateUserPermissionResponse
{
    [JsonPropertyName("user_id")]
    public int UserId { get; init; }

    [JsonPropertyName("permission_id")]
    public int PermissionId { get; init; }

    [JsonPropertyName("permission_code")]
    public string PermissionCode { get; init; } = string.Empty;

    [JsonPropertyName("permission_name")]
    public string PermissionName { get; init; } = string.Empty;

    [JsonPropertyName("module")]
    public string? Module { get; init; }

    [JsonPropertyName("is_granted")]
    public bool IsGranted { get; init; }

    [JsonPropertyName("is_active")]
    public bool IsActive { get; init; }

    [JsonPropertyName("update_date")]
    public DateTime? UpdateDate { get; init; }

    [JsonPropertyName("update_by")]
    public int? UpdateBy { get; init; }
}
