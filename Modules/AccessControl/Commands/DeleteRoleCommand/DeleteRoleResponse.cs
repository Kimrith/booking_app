using System.Text.Json.Serialization;

namespace booking_app.Modules.AccessControl.Commands.DeleteRoleCommand;

public sealed record DeleteRoleResponse
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("code")]
    public string Code { get; init; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("is_active")]
    public bool IsActive { get; init; }

    [JsonPropertyName("delete_date")]
    public DateTime? DeleteDate { get; init; }

    [JsonPropertyName("delete_by")]
    public int? DeleteBy { get; init; }
}
