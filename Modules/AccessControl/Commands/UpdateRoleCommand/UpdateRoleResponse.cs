using System.Text.Json.Serialization;

namespace booking_app.Modules.AccessControl.Commands.UpdateRoleCommand;

public sealed record UpdateRoleResponse
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("code")]
    public string Code { get; init; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("is_active")]
    public bool IsActive { get; init; }

    [JsonPropertyName("update_date")]
    public DateTime? UpdateDate { get; init; }

    [JsonPropertyName("update_by")]
    public int? UpdateBy { get; init; }
}
