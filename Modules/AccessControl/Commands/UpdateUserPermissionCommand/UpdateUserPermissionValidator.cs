using FluentValidation;

namespace booking_app.Modules.AccessControl.Commands.UpdateUserPermissionCommand;

public sealed class UpdateUserPermissionValidator : AbstractValidator<UpdateUserPermissionCommand>
{
    public UpdateUserPermissionValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .WithMessage("User ID must be greater than 0.");

        RuleFor(x => x.PermissionId)
            .GreaterThan(0)
            .WithMessage("Permission ID must be greater than 0.");
    }
}
