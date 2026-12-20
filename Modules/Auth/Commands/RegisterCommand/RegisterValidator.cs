using FluentValidation;

namespace booking_app.Modules.Auth.Commands.RegisterCommand;

public sealed class RegisterValidator : AbstractValidator<RegisterCommand>
{
    public RegisterValidator()
    {
        RuleFor(x => x.Username)
            .Must(username => !string.IsNullOrWhiteSpace(username))
            .WithMessage("Username is required.")
            .Must(username => username is null || username.Trim().Length is >= 3 and <= 50)
            .WithMessage("Username must be between 3 and 50 characters.")
            .Matches("^\\s*[A-Za-z0-9._-]*\\s*$")
            .WithMessage("Username may only contain letters, numbers, '.', '_' and '-'.");

        RuleFor(x => x.Email)
            .Must(email => !string.IsNullOrWhiteSpace(email))
            .WithMessage("Email is required.")
            .MaximumLength(150)
            .WithMessage("Email must not exceed 150 characters.")
            .EmailAddress()
            .WithMessage("Email is not a valid email address.");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Password is required.")
            .MinimumLength(8)
            .WithMessage("Password must be at least 8 characters.")
            .MaximumLength(100)
            .WithMessage("Password must not exceed 100 characters.")
            .Matches("[A-Z]")
            .WithMessage("Password must contain at least one uppercase letter.")
            .Matches("[a-z]")
            .WithMessage("Password must contain at least one lowercase letter.")
            .Matches("[0-9]")
            .WithMessage("Password must contain at least one digit.");

        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.Password)
            .WithMessage("Confirm password does not match password.");

        RuleFor(x => x.FirstName)
            .MaximumLength(100)
            .WithMessage("First name must not exceed 100 characters.");

        RuleFor(x => x.LastName)
            .MaximumLength(100)
            .WithMessage("Last name must not exceed 100 characters.");

        RuleFor(x => x.PhoneNumber)
            .MaximumLength(20)
            .WithMessage("Phone number must not exceed 20 characters.");
    }
}
