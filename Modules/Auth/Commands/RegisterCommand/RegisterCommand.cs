using System.Text.Json.Serialization;
using MediatR;

namespace booking_app.Modules.Auth.Commands.RegisterCommand;

public sealed record RegisterCommand : IRequest<RegisterResponse>
{
    [JsonPropertyName("username")]
    public string Username { get; init; } = string.Empty;

    [JsonPropertyName("email")]
    public string Email { get; init; } = string.Empty;

    [JsonPropertyName("password")]
    public string Password { get; init; } = string.Empty;

    [JsonPropertyName("confirm_password")]
    public string ConfirmPassword { get; init; } = string.Empty;

    [JsonPropertyName("first_name")]
    public string? FirstName { get; init; }

    [JsonPropertyName("last_name")]
    public string? LastName { get; init; }

    [JsonPropertyName("phone_number")]
    public string? PhoneNumber { get; init; }
}
