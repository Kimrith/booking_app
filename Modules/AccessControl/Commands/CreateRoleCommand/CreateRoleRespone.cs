using System.Text.Json.Serialization;

namespace booking_app.Modules.AccessControl.Commands.CreateRoleCommand;

public sealed class CreateRoleResponse
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("code")]
    public string Code { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("is_active")]
    public bool IsActive { get; set; }
    [JsonPropertyName("create_date")]
    public DateTime CreateDate { get; set; } 
    [JsonPropertyName("create_by")]
    public int? CreateBy { get; set; }
}
