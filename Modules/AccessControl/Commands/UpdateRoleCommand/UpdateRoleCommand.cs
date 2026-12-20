using MediatR;
using System.Text.Json.Serialization;

namespace booking_app.Modules.AccessControl.Commands.UpdateRoleCommand;

public sealed record UpdateRoleCommand : IRequest<UpdateRoleResponse?>
{
    [JsonIgnore]
    public int Id { get; init; }

    [JsonPropertyName("code")]
    public string Code { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("is_active")]
    public bool? IsActive { get; init; }
}
