using booking_app.Common.Database;
using booking_app.Common.Exceptions;
using booking_app.Modules.Auth.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace booking_app.Modules.Auth.Commands.RegisterCommand;

public sealed class RegisterHandler(BookingDbContext context, IPasswordHasher<User> passwordHasher)
    : IRequestHandler<RegisterCommand, RegisterResponse>
{
    public async Task<RegisterResponse> Handle(RegisterCommand command, CancellationToken cancellationToken)
    {
        var username = command.Username.Trim();
        var email = command.Email.Trim().ToLowerInvariant();

        // Usernames/emails stay reserved even for soft-deleted users (unique index covers all rows).
        var usernameTaken = await context.Users
            .AsNoTracking()
            .AnyAsync(user => user.Username == username, cancellationToken);
        if (usernameTaken)
        {
            throw AlreadyExistsException.For<User>("username", username);
        }

        var emailTaken = await context.Users
            .AsNoTracking()
            .AnyAsync(user => user.Email == email, cancellationToken);
        if (emailTaken)
        {
            throw AlreadyExistsException.For<User>("email", email);
        }

        var newUser = new User
        {
            Username = username,
            Email = email,
            FirstName = NullIfWhiteSpace(command.FirstName),
            LastName = NullIfWhiteSpace(command.LastName),
            PhoneNumber = NullIfWhiteSpace(command.PhoneNumber)
        };
        newUser.PasswordHash = passwordHasher.HashPassword(newUser, command.Password);

        await context.Users.AddAsync(newUser, cancellationToken);
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.IsUniqueConstraintViolation())
        {
            throw AlreadyExistsException.For<User>("username or email");
        }

        return new RegisterResponse
        {
            Id = newUser.Id,
            Username = newUser.Username,
            Email = newUser.Email,
            FirstName = newUser.FirstName,
            LastName = newUser.LastName,
            PhoneNumber = newUser.PhoneNumber,
            IsActive = newUser.IsActive,
            CreateDate = newUser.CreateDate
        };
    }

    private static string? NullIfWhiteSpace(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
