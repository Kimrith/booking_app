using booking_app.Common.Exceptions;
using booking_app.Common.Result;
using booking_app.Modules.AccessControl.Commands.CreatePermissionCommand;
using booking_app.Modules.AccessControl.Commands.DeletePermissionCommand;
using booking_app.Modules.AccessControl.Commands.UpdatePermissionCommand;
using booking_app.Modules.AccessControl.Query.GetPemissionById;
using booking_app.Modules.AccessControl.Query.GetPermissionList;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace booking_app.Modules.AccessControl.Controllers;

[ApiController]
[Route("api/permissions")]
public sealed class PermissionController(ISender sender) : AccessControlControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<GetPermissionListResponse>>>> GetAll(
        [FromQuery] GetPermissionQuery query,
        CancellationToken cancellationToken)
    {
        try
        {
            var permissions = await sender.Send(query, cancellationToken);
            return OkResponse(permissions);
        }
        catch (ValidationException exception)
        {
            return ValidationProblemResult(exception);
        }
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<GetPermissionByIdResponse>>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            var permission = await sender.Send(new GetPermissionByIdQuery { Id = id }, cancellationToken);
            return permission is null
                ? NotFoundProblemResult($"Permission with ID {id} was not found.")
                : OkResponse(permission);
        }
        catch (ValidationException exception)
        {
            return ValidationProblemResult(exception);
        }
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<ApiResponse<CreatePermissionResponse>>> Create(
        [FromBody] CreatePermissionCommand command,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await sender.Send(command, cancellationToken);
            return CreatedResponse(nameof(GetById), new { id = response.Id }, response, "Permission created successfully.");
        }
        catch (ValidationException exception)
        {
            return ValidationProblemResult(exception);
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

    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<UpdatePermissionResponse>>> Update(
        int id,
        [FromBody] UpdatePermissionCommand command,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await sender.Send(command with { Id = id }, cancellationToken);
            return response is null
                ? NotFoundProblemResult($"Permission with ID {id} was not found.")
                : OkResponse(response, "Permission updated successfully.");
        }
        catch (ValidationException exception)
        {
            return ValidationProblemResult(exception);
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

    [HttpDelete("{id:int}")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<DeletePermissionResponse>>> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await sender.Send(new DeletePermissionCommand(id), cancellationToken);
            return response is null
                ? NotFoundProblemResult($"Permission with ID {id} was not found.")
                : OkResponse(response, "Permission deleted successfully.");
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
