using System.Text.Json.Serialization;
using MediatR;

namespace booking_app.Modules.AccessControl.Commands.AssignUserRoleCommand;

public sealed record AssignUserRoleCommand : IRequest<AssignUserRoleResponse>
{
    [JsonPropertyName("user_id")]
    public int UserId { get; init; }

    [JsonPropertyName("role_id")]
    public int RoleId { get; init; }
}
