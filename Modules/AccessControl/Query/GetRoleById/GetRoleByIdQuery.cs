using System.Text.Json.Serialization;
using MediatR;

namespace booking_app.Modules.AccessControl.Query.GetRoleById;

public sealed record GetRoleByIdQuery : IRequest<GetRoleByIdResponse?>
{
    [JsonPropertyName("id")]
    public int Id { get; init; }
} 
