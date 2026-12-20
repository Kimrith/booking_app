using System.Text.Json.Serialization;

namespace booking_app.Modules.AccessControl.Commands.RemoveUserPermissionCommand;

public sealed record RemoveUserPermissionResponse
{
    [JsonPropertyName("user_id")]
    public int UserId { get; init; }

    [JsonPropertyName("permission_id")]
    public int PermissionId { get; init; }

    [JsonPropertyName("is_granted")]
    public bool IsGranted { get; init; }

    [JsonPropertyName("is_active")]
    public bool IsActive { get; init; }

    [JsonPropertyName("delete_date")]
    public DateTime? DeleteDate { get; init; }

    [JsonPropertyName("delete_by")]
    public int? DeleteBy { get; init; }
}
