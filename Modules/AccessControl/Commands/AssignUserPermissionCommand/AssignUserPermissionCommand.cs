using System.Text.Json.Serialization;
using MediatR;

namespace booking_app.Modules.AccessControl.Commands.AssignUserPermissionCommand;

public sealed record AssignUserPermissionCommand : IRequest<AssignUserPermissionResponse>
{
    [JsonPropertyName("user_id")]
    public int UserId { get; init; }

    [JsonPropertyName("permission_id")]
    public int PermissionId { get; init; }

    [JsonPropertyName("is_granted")]
    public bool IsGranted { get; init; } = true;
}
