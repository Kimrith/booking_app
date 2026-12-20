using FluentValidation;

namespace booking_app.Modules.AccessControl.Commands.UpdatePermissionCommand;

public sealed class UpdatePermissionValidator : AbstractValidator<UpdatePermissionCommand>
{
    public UpdatePermissionValidator()
    {
        RuleFor(command => command.Id).GreaterThan(0);

        RuleFor(command => command.Code)
            .Must(code => !string.IsNullOrWhiteSpace(code))
            .WithMessage("Code is required.")
            .MaximumLength(100)
            .WithMessage("Code must not exceed 100 characters.");

        RuleFor(command => command.Name)
            .Must(name => !string.IsNullOrWhiteSpace(name))
            .WithMessage("Name is required.")
            .MaximumLength(100)
            .WithMessage("Name must not exceed 100 characters.");

        RuleFor(command => command.Module)
            .MaximumLength(100)
            .WithMessage("Module must not exceed 100 characters.");

        RuleFor(command => command.Description)
            .MaximumLength(250)
            .WithMessage("Description must not exceed 250 characters.");
    }
}
