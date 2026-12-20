namespace booking_app.Modules.AccessControl.Query.GetPemissionById;

using FluentValidation;
public class GetPermissionByIdValidator : AbstractValidator<GetPermissionByIdQuery>
{
    public GetPermissionByIdValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("Id must be greater than 0");
    }
}
