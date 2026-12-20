using MediatR;

namespace booking_app.Modules.AccessControl.Commands.DeletePermissionCommand;

public sealed record DeletePermissionCommand(int Id) : IRequest<DeletePermissionResponse?>;
