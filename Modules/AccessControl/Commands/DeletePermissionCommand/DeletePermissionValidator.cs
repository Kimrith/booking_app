using FluentValidation;

namespace booking_app.Modules.AccessControl.Commands.DeletePermissionCommand;

public sealed class DeletePermissionValidator : AbstractValidator<DeletePermissionCommand>
{
    public DeletePermissionValidator()
    {
        RuleFor(command => command.Id).GreaterThan(0);
    }
}
