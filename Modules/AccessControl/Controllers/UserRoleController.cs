using booking_app.Common.Exceptions;
using booking_app.Common.Result;
using booking_app.Modules.AccessControl.Commands.AssignUserRoleCommand;
using booking_app.Modules.AccessControl.Commands.RemoveUserRoleCommand;
using booking_app.Modules.AccessControl.Query.GetUserRoleList;
using booking_app.Modules.AccessControl.Query.GetUserRolesByUserId;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace booking_app.Modules.AccessControl.Controllers;

[ApiController]
[Route("api/user-roles")]
public sealed class UserRoleController(ISender sender) : AccessControlControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<GetUserRoleListResponse>>>> GetAll(
        [FromQuery] GetUserRoleListQuery query,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await sender.Send(query, cancellationToken);
            return OkResponse(result);
        }
        catch (ValidationException exception)
        {
            return ValidationProblemResult(exception);
        }
    }

    [HttpGet("users/{userId:int}")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<GetUserRoleListResponse>>>> GetByUserId(
        int userId,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await sender.Send(new GetUserRolesByUserIdQuery(userId), cancellationToken);
            return OkResponse(result);
        }
        catch (ValidationException exception)
        {
            return ValidationProblemResult(exception);
        }
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<ApiResponse<AssignUserRoleResponse>>> Assign(
        [FromBody] AssignUserRoleCommand command,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await sender.Send(command, cancellationToken);
            return CreatedResponse(
                nameof(GetByUserId),
                new { userId = response.UserId },
                response,
                "Role assigned to user successfully.");
        }
        catch (ValidationException exception)
        {
            return ValidationProblemResult(exception);
        }
        catch (KeyNotFoundException exception)
        {
            return NotFoundProblemResult(exception.Message);
        }
        catch (AlreadyExistsException exception)
        {
            return ConflictProblemResult(exception);
        }
        catch (UnauthorizedAccessException exception)
        {
            return UnauthorizedProblemResult(exception);
        }
    }

    [HttpDelete("{userId:int}/{roleId:int}")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<RemoveUserRoleResponse>>> Remove(
        int userId,
        int roleId,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await sender.Send(new RemoveUserRoleCommand(userId, roleId), cancellationToken);
            return response is null
                ? NotFoundProblemResult($"Role {roleId} for user {userId} was not found.")
                : OkResponse(response, "Role removed from user successfully.");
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
}
