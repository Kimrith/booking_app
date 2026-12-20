using System.Text.Json.Serialization;

namespace booking_app.Modules.AccessControl.Commands.RemoveUserRoleCommand;

public sealed record RemoveUserRoleResponse
{
    [JsonPropertyName("user_id")]
    public int UserId { get; init; }

    [JsonPropertyName("role_id")]
    public int RoleId { get; init; }

    [JsonPropertyName("is_active")]
    public bool IsActive { get; init; }

    [JsonPropertyName("delete_date")]
    public DateTime? DeleteDate { get; init; }

    [JsonPropertyName("delete_by")]
    public int? DeleteBy { get; init; }
}
