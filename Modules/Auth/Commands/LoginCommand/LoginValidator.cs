using FluentValidation;

namespace booking_app.Modules.Auth.Commands.LoginCommand;

public sealed class LoginValidator : AbstractValidator<LoginCommand>
{
    public LoginValidator()
    {
        RuleFor(x => x.UsernameOrEmail)
            .Must(value => !string.IsNullOrWhiteSpace(value))
            .WithMessage("Username or email is required.")
            .MaximumLength(150)
            .WithMessage("Username or email must not exceed 150 characters.");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Password is required.")
            .MaximumLength(100)
            .WithMessage("Password must not exceed 100 characters.");
    }
}
