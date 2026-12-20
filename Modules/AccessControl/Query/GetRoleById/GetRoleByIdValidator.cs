using FluentValidation;

namespace booking_app.Modules.AccessControl.Query.GetRoleById;

public sealed class GetRoleByIdValidator : AbstractValidator<GetRoleByIdQuery>
{
    public GetRoleByIdValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("Role ID must be greater than 0.");
    }
}

