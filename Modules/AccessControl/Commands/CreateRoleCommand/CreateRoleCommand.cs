using MediatR;
using System.Text.Json.Serialization;

namespace booking_app.Modules.AccessControl.Commands.CreateRoleCommand;

public sealed record CreateRoleCommand : IRequest<CreateRoleResponse>
{
    [JsonPropertyName("code")]
    public string Code { get; set; } = string.Empty;
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    [JsonPropertyName("description")]
    public string? Description { get; set; } = null;
}