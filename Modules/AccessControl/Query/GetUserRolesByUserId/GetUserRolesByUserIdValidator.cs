using FluentValidation;

namespace booking_app.Modules.AccessControl.Query.GetUserRolesByUserId;

public sealed class GetUserRolesByUserIdValidator : AbstractValidator<GetUserRolesByUserIdQuery>
{
    public GetUserRolesByUserIdValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .WithMessage("User ID must be greater than 0.");
    }
}
