using FluentValidation;

namespace booking_app.Modules.AccessControl.Query.GetUserPermissionsByUserId;

public sealed class GetUserPermissionsByUserIdValidator : AbstractValidator<GetUserPermissionsByUserIdQuery>
{
    public GetUserPermissionsByUserIdValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .WithMessage("User ID must be greater than 0.");
    }
}
