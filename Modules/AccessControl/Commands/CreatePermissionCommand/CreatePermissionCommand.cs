using MediatR;
using System.Text.Json.Serialization;

namespace booking_app.Modules.AccessControl.Commands.CreatePermissionCommand;

public sealed record CreatePermissionCommand : IRequest<CreatePermissionResponse>
{
    [JsonPropertyName("code")]
    public string Code { get; init; } = string.Empty;
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;
    [JsonPropertyName("module")]
    public string? Module { get; init; }
    [JsonPropertyName("description")]
    public string? Description { get; init; }
}
