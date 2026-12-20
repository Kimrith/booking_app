using booking_app.Common.Exceptions;
using booking_app.Common.Result;
using booking_app.Modules.AccessControl.Commands.AssignUserPermissionCommand;
using booking_app.Modules.AccessControl.Commands.RemoveUserPermissionCommand;
using booking_app.Modules.AccessControl.Commands.UpdateUserPermissionCommand;
using booking_app.Modules.AccessControl.Query.GetUserPermissionList;
using booking_app.Modules.AccessControl.Query.GetUserPermissionsByUserId;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace booking_app.Modules.AccessControl.Controllers;

[ApiController]
[Route("api/user-permissions")]
public sealed class UserPermissionController(ISender sender) : AccessControlControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<GetUserPermissionListResponse>>>> GetAll(
        [FromQuery] GetUserPermissionListQuery query,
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
    public async Task<ActionResult<ApiResponse<IReadOnlyList<GetUserPermissionListResponse>>>> GetByUserId(
        int userId,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await sender.Send(new GetUserPermissionsByUserIdQuery(userId), cancellationToken);
            return OkResponse(result);
        }
        catch (ValidationException exception)
        {
            return ValidationProblemResult(exception);
        }
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<ApiResponse<AssignUserPermissionResponse>>> Assign(
        [FromBody] AssignUserPermissionCommand command,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await sender.Send(command, cancellationToken);
            return CreatedResponse(
                nameof(GetByUserId),
                new { userId = response.UserId },
                response,
                "Permission assigned to user successfully.");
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

    [HttpPut("{userId:int}/{permissionId:int}")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<UpdateUserPermissionResponse>>> Update(
        int userId,
        int permissionId,
        [FromBody] UpdateUserPermissionCommand command,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await sender.Send(
                command with { UserId = userId, PermissionId = permissionId },
                cancellationToken);
            return response is null
                ? NotFoundProblemResult($"Permission {permissionId} for user {userId} was not found.")
                : OkResponse(response, "User permission updated successfully.");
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

    [HttpDelete("{userId:int}/{permissionId:int}")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<RemoveUserPermissionResponse>>> Remove(
        int userId,
        int permissionId,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await sender.Send(
                new RemoveUserPermissionCommand(userId, permissionId),
                cancellationToken);
            return response is null
                ? NotFoundProblemResult($"Permission {permissionId} for user {userId} was not found.")
                : OkResponse(response, "Permission removed from user successfully.");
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
