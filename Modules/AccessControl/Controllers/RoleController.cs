using booking_app.Common.Exceptions;
using booking_app.Common.Result;
using booking_app.Modules.AccessControl.Commands.CreateRoleCommand;
using booking_app.Modules.AccessControl.Commands.DeleteRoleCommand;
using booking_app.Modules.AccessControl.Commands.UpdateRoleCommand;
using booking_app.Modules.AccessControl.Query.GetRoleById;
using booking_app.Modules.AccessControl.Query.GetRoleList;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace booking_app.Modules.AccessControl.Controllers;

[ApiController]
[Route("api/roles")]
public sealed class RoleController(ISender sender) : AccessControlControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<GetRoleListResponse>>>> GetAll(
        [FromQuery] GetRoleListQuery query,
        CancellationToken cancellationToken)
    {
        try
        {
            var roles = await sender.Send(query, cancellationToken);
            return OkResponse(roles);
        }
        catch (ValidationException exception)
        {
            return ValidationProblemResult(exception);
        }
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<GetRoleByIdResponse>>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            var role = await sender.Send(new GetRoleByIdQuery { Id = id }, cancellationToken);
            return role is null
                ? NotFoundProblemResult($"Role with ID {id} was not found.")
                : OkResponse(role);
        }
        catch (ValidationException exception)
        {
            return ValidationProblemResult(exception);
        }
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<ApiResponse<CreateRoleResponse>>> Create(
        [FromBody] CreateRoleCommand command,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await sender.Send(command, cancellationToken);
            return CreatedResponse(nameof(GetById), new { id = response.Id }, response, "Role created successfully.");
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
    public async Task<ActionResult<ApiResponse<UpdateRoleResponse>>> Update(
        int id,
        [FromBody] UpdateRoleCommand command,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await sender.Send(command with { Id = id }, cancellationToken);
            return response is null
                ? NotFoundProblemResult($"Role with ID {id} was not found.")
                : OkResponse(response, "Role updated successfully.");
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
    public async Task<ActionResult<ApiResponse<DeleteRoleResponse>>> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await sender.Send(new DeleteRoleCommand(id), cancellationToken);
            return response is null
                ? NotFoundProblemResult($"Role with ID {id} was not found.")
                : OkResponse(response, "Role deleted successfully.");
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
