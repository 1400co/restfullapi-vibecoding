using Core.Application.DTOs;
using Core.Application.Interfaces;

namespace Core.Application.Services;

/// <summary>
/// Authentication service implementation
/// </summary>
public class AuthService : IAuthService
{
    private readonly IJwtService _jwtService;

    public AuthService(IJwtService jwtService)
    {
        _jwtService = jwtService;
    }

    /// <summary>
    /// Authenticates a user and generates a JWT token
    /// </summary>
    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        // Validate credentials
        var isValid = await ValidateCredentialsAsync(request.Username, request.Password);
        
        if (!isValid)
        {
            return null;
        }

        // Generate token
        var token = _jwtService.GenerateToken(
            request.Username, 
            Guid.NewGuid().ToString() // TODO: Replace with actual user ID from database
        );

        var expiresAt = _jwtService.GetTokenExpiration();

        return new LoginResponse
        {
            Token = token,
            Username = request.Username,
            ExpiresAt = expiresAt
        };
    }

    /// <summary>
    /// Validates user credentials
    /// TODO: Replace with actual database validation
    /// </summary>
    public Task<bool> ValidateCredentialsAsync(string username, string password)
    {
        // TEMPORAL: Validación hardcodeada para demostración
        // TODO: Implementar validación real contra base de datos con hash de contraseña
        
        // Usuarios de prueba
        var validUsers = new Dictionary<string, string>
        {
            { "admin", "admin123" },
            { "user", "user123" }
        };

        var isValid = validUsers.TryGetValue(username, out var storedPassword) 
                      && storedPassword == password;

        return Task.FromResult(isValid);
    }
}

