using System.Security.Claims;

namespace Core.Application.DTOs;

/// <summary>
/// Result of token validation
/// </summary>
public record TokenValidationResult
{
    public bool IsValid { get; init; }
    public IEnumerable<Claim>? Claims { get; init; }
    public string? ErrorMessage { get; init; }
}

