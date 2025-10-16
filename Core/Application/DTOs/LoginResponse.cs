namespace Core.Application.DTOs;

/// <summary>
/// Login response DTO with JWT token
/// </summary>
public record LoginResponse
{
    public string Token { get; init; } = string.Empty;
    public string Username { get; init; } = string.Empty;
    public DateTime ExpiresAt { get; init; }
}

