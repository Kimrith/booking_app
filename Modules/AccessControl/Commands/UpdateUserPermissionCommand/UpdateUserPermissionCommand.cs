using System.Text.Json.Serialization;
using MediatR;

namespace booking_app.Modules.AccessControl.Commands.UpdateUserPermissionCommand;

public sealed record UpdateUserPermissionCommand : IRequest<UpdateUserPermissionResponse?>
{
    [JsonIgnore]
    public int UserId { get; init; }

    [JsonIgnore]
    public int PermissionId { get; init; }

    [JsonPropertyName("is_granted")]
    public bool IsGranted { get; init; }

    [JsonPropertyName("is_active")]
    public bool? IsActive { get; init; }
}
