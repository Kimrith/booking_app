using MediatR;

namespace booking_app.Modules.AccessControl.Commands.RemoveUserRoleCommand;

public sealed record RemoveUserRoleCommand(int UserId, int RoleId) : IRequest<RemoveUserRoleResponse?>;
