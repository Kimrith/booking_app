using MediatR;
using System.Text.Json.Serialization;

namespace booking_app.Modules.AccessControl.Query.GetPemissionById;

public sealed class GetPermissionByIdQuery : IRequest<GetPermissionByIdResponse?>
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
}
