using System.Text.Json.Serialization;

namespace booking_app.Modules.AccessControl.Commands.DeletePermissionCommand;

public sealed record DeletePermissionResponse
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("code")]
    public string Code { get; init; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("module")]
    public string? Module { get; init; }

    [JsonPropertyName("is_active")]
    public bool IsActive { get; init; }

    [JsonPropertyName("delete_date")]
    public DateTime? DeleteDate { get; init; }

    [JsonPropertyName("delete_by")]
    public int? DeleteBy { get; init; }
}
