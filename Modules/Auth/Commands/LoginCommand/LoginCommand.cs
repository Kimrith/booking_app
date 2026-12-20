using System.Text.Json.Serialization;
using MediatR;

namespace booking_app.Modules.Auth.Commands.LoginCommand;

public sealed record LoginCommand : IRequest<LoginResponse>
{
    /// <summary>Username or email address.</summary>
    [JsonPropertyName("username_or_email")]
    public string UsernameOrEmail { get; init; } = string.Empty;

    [JsonPropertyName("password")]
    public string Password { get; init; } = string.Empty;
}
