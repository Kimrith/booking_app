using System.Text.Json.Serialization;

namespace booking_app.Common.Result;

public sealed class ApiResponse<T>
{
    [JsonPropertyName("success")]
    public bool Success { get; init; } = true;

    [JsonPropertyName("status")]
    public int Status { get; init; } = StatusCodes.Status200OK;

    [JsonPropertyName("message")]
    public string Message { get; init; } = string.Empty;

    [JsonPropertyName("data")]
    public T? Data { get; init; }

    [JsonPropertyName("errors")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IDictionary<string, string[]>? Errors { get; init; }

    public static ApiResponse<T> Ok(
        T data,
        string message = "Success",
        int status = StatusCodes.Status200OK)
    {
        return new ApiResponse<T>
        {
            Success = true,
            Status = status,
            Message = message,
            Data = data
        };
    }

    public static ApiResponse<T> Fail(
        string message,
        int status,
        IDictionary<string, string[]>? errors = null)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Status = status,
            Message = message,
            Data = default,
            Errors = errors
        };
    }
}
