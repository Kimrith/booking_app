using FluentValidation;

namespace booking_app.Modules.AccessControl.Query.GetUserPermissionList;

public sealed class GetUserPermissionListValidator : AbstractValidator<GetUserPermissionListQuery>
{
    public GetUserPermissionListValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThan(0)
            .WithMessage("Page number must be greater than 0.");

        RuleFor(x => x.PageSize)
            .GreaterThan(0)
            .LessThanOrEqualTo(100)
            .WithMessage("Page size must be between 1 and 100.");

        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .When(x => x.UserId.HasValue)
            .WithMessage("User ID must be greater than 0.");

        RuleFor(x => x.PermissionId)
            .GreaterThan(0)
            .When(x => x.PermissionId.HasValue)
            .WithMessage("Permission ID must be greater than 0.");

        RuleFor(x => x.Search)
            .MaximumLength(100)
            .When(x => !string.IsNullOrWhiteSpace(x.Search))
            .WithMessage("Search term must not exceed 100 characters.");
    }
}
