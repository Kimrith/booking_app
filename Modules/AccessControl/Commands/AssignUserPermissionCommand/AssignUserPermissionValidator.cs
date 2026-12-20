using FluentValidation;

namespace booking_app.Modules.AccessControl.Commands.AssignUserPermissionCommand;

public sealed class AssignUserPermissionValidator : AbstractValidator<AssignUserPermissionCommand>
{
    public AssignUserPermissionValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .WithMessage("User ID must be greater than 0.");

        RuleFor(x => x.PermissionId)
            .GreaterThan(0)
            .WithMessage("Permission ID must be greater than 0.");
    }
}
