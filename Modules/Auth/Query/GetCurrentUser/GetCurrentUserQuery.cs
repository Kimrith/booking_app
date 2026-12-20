using MediatR;

namespace booking_app.Modules.Auth.Query.GetCurrentUser;

public sealed record GetCurrentUserQuery : IRequest<GetCurrentUserResponse?>
{
    public int UserId { get; init; }
}
