using booking_app.Common.Exceptions;
using booking_app.Common.Result;
using booking_app.Modules.AccessControl.Controllers;
using booking_app.Modules.Auth.Commands.LoginCommand;
using booking_app.Modules.Auth.Commands.RegisterCommand;
using booking_app.Modules.Auth.Query.GetCurrentUser;
using booking_app.Modules.Auth.Services;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace booking_app.Modules.Auth.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(ISender sender) : AccessControlControllerBase
{
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<RegisterResponse>>> Register(
        [FromBody] RegisterCommand command,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await sender.Send(command, cancellationToken);
            return CreatedResponse(response, "User registered successfully.");
        }
        catch (ValidationException exception)
        {
            return ValidationProblemResult(exception);
        }
        catch (AlreadyExistsException exception)
        {
            return ConflictProblemResult(exception);
        }
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> Login(
        [FromBody] LoginCommand command,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await sender.Send(command, cancellationToken);
            return OkResponse(response, "Login successful.");
        }
        catch (ValidationException exception)
        {
            return ValidationProblemResult(exception);
        }
        catch (UnauthorizedAccessException exception)
        {
            return UnauthorizedProblemResult(exception);
        }
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<GetCurrentUserResponse>>> Me(CancellationToken cancellationToken)
    {
        if (!int.TryParse(User.FindFirst(AuthClaimTypes.UserId)?.Value, out var userId))
        {
            return UnauthorizedProblemResult(new UnauthorizedAccessException("Invalid user token."));
        }

        var user = await sender.Send(new GetCurrentUserQuery { UserId = userId }, cancellationToken);
        return user is null
            ? NotFoundProblemResult($"User with ID {userId} was not found.")
            : OkResponse(user);
    }
}
