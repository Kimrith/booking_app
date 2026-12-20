using booking_app.Common.Exceptions;
using booking_app.Common.Result;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace booking_app.Modules.AccessControl.Controllers;

public abstract class AccessControlControllerBase : ControllerBase
{
    protected ActionResult<ApiResponse<T>> OkResponse<T>(T data, string message = "Success")
    {
        return Ok(ApiResponse<T>.Ok(data, message, StatusCodes.Status200OK));
    }

    protected ActionResult<ApiResponse<T>> CreatedResponse<T>(
        string actionName,
        object? routeValues,
        T data,
        string message = "Created successfully.")
    {
        return CreatedAtAction(
            actionName,
            routeValues,
            ApiResponse<T>.Ok(data, message, StatusCodes.Status201Created));
    }

    protected ActionResult<ApiResponse<T>> CreatedResponse<T>(
        T data,
        string message = "Created successfully.")
    {
        return StatusCode(
            StatusCodes.Status201Created,
            ApiResponse<T>.Ok(data, message, StatusCodes.Status201Created));
    }

    protected ActionResult ValidationProblemResult(ValidationException exception)
    {
        var errors = exception.Errors
            .GroupBy(error => error.PropertyName)
            .ToDictionary(
                group => group.Key,
                group => group.Select(error => error.ErrorMessage).ToArray());

        return BadRequest(ApiResponse<object?>.Fail(
            "One or more validation errors occurred.",
            StatusCodes.Status400BadRequest,
            errors));
    }

    protected ActionResult ConflictProblemResult(AlreadyExistsException exception)
    {
        return Conflict(ApiResponse<object?>.Fail(
            exception.Message,
            StatusCodes.Status409Conflict));
    }

    protected ActionResult NotFoundProblemResult(string detail)
    {
        return NotFound(ApiResponse<object?>.Fail(
            detail,
            StatusCodes.Status404NotFound));
    }

    protected ActionResult UnauthorizedProblemResult(UnauthorizedAccessException exception)
    {
        return Unauthorized(ApiResponse<object?>.Fail(
            exception.Message,
            StatusCodes.Status401Unauthorized));
    }
}
