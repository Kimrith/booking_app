using FluentValidation;

namespace booking_app.Modules.AccessControl.Commands.CreateRoleCommand;

public sealed class CreateRoleValidator : AbstractValidator<CreateRoleCommand>
{
    public CreateRoleValidator()
    {
        RuleFor(x => x.Code)
            .Must(code => !string.IsNullOrWhiteSpace(code))
            .WithMessage("Role code is required.")
            .MaximumLength(50)
            .WithMessage("Role code must not exceed 50 characters.");

        RuleFor(x => x.Name)
            .Must(name => !string.IsNullOrWhiteSpace(name))
            .WithMessage("Role name is required.")
            .MaximumLength(100)
            .WithMessage("Role name must not exceed 100 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(250)
            .WithMessage("Description must not exceed 250 characters.");
    }
}
