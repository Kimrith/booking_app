using MediatR;

namespace booking_app.Modules.AccessControl.Commands.DeleteRoleCommand;

public sealed record DeleteRoleCommand(int Id) : IRequest<DeleteRoleResponse?>;
