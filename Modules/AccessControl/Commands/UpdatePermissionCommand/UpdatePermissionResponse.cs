using System.Text.Json.Serialization;

namespace booking_app.Modules.AccessControl.Commands.UpdatePermissionCommand;

public sealed record UpdatePermissionResponse
{
    [JsonPropertyName("id")]
    public int Id { get; init; }
    [JsonPropertyName("code")]
    public string Code { get; init; } = string.Empty;
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;
    [JsonPropertyName("module")]
    public string? Module { get; init; }
    [JsonPropertyName("description")]
    public string? Description { get; init; }
    [JsonPropertyName("is_active")]
    public bool IsActive { get; init; }

    [JsonPropertyName("update_date")]
    public DateTime? UpdateDate { get; init; }

    [JsonPropertyName("update_by")]
    public int? UpdateBy { get; init; }
}
