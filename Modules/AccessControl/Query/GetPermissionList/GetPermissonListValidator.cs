using FluentValidation;

namespace booking_app.Modules.AccessControl.Query.GetPermissionList;

public sealed class GetPermissionListValidator : AbstractValidator<GetPermissionQuery>
{
    public GetPermissionListValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThan(0)
            .WithMessage("Page number must be greater than 0.");

        RuleFor(x => x.PageSize)
            .GreaterThan(0)
            .LessThanOrEqualTo(100)
            .WithMessage("Page size must be between 1 and 100.");

        RuleFor(x => x.Search)
            .MaximumLength(100)
            .When(x => !string.IsNullOrWhiteSpace(x.Search))
            .WithMessage("Search term must not exceed 100 characters.");
    }
}
