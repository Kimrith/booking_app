using MediatR;

namespace booking_app.Modules.AccessControl.Commands.RemoveUserPermissionCommand;

// DeleteBy is no longer sent by the client; the handler takes it from the logged-in user (JWT).
public sealed record RemoveUserPermissionCommand(int UserId, int PermissionId) : IRequest<RemoveUserPermissionResponse?>;
