using System.Security.Claims;
using Core.Application.DTOs;

namespace Core.Application.Interfaces;

/// <summary>
/// Service for JWT token operations
/// </summary>
public interface IJwtService
{
    /// <summary>
    /// Generates a JWT token for a user
    /// </summary>
    /// <param name="username">Username</param>
    /// <param name="userId">User ID</param>
    /// <param name="additionalClaims">Additional claims to include in the token</param>
    /// <returns>JWT token string</returns>
    string GenerateToken(string username, string userId, IEnumerable<Claim>? additionalClaims = null);

    /// <summary>
    /// Validates a JWT token
    /// </summary>
    /// <param name="token">Token to validate</param>
    /// <returns>Validation result with claims if valid</returns>
    TokenValidationResult ValidateToken(string token);

    /// <summary>
    /// Gets the expiration date for a token
    /// </summary>
    /// <returns>Expiration DateTime</returns>
    DateTime GetTokenExpiration();
}

