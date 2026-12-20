using FluentValidation;

namespace booking_app.Modules.AccessControl.Commands.DeleteRoleCommand;

public sealed class DeleteRoleValidator : AbstractValidator<DeleteRoleCommand>
{
    public DeleteRoleValidator()
    {
        RuleFor(command => command.Id).GreaterThan(0);
    }
}
