using Core.Application.DTOs;
using Core.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

/// <summary>
/// Authentication controller for login and token management
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    /// <summary>
    /// Authenticates a user and returns a JWT token
    /// </summary>
    /// <param name="request">Login credentials</param>
    /// <returns>JWT token if successful</returns>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invalid login request model for user: {Username}", request.Username);
            return BadRequest(ModelState);
        }

        _logger.LogInformation("Login attempt for user: {Username} from IP: {IpAddress}", 
            request.Username, 
            HttpContext.Connection.RemoteIpAddress?.ToString());

        var response = await _authService.LoginAsync(request);

        if (response == null)
        {
            _logger.LogWarning("Failed login attempt for user: {Username} from IP: {IpAddress}", 
                request.Username, 
                HttpContext.Connection.RemoteIpAddress?.ToString());
            return Unauthorized(new { message = "Credenciales inválidas" });
        }

        _logger.LogInformation("Successful login for user: {Username} - Token expires at: {ExpiresAt}", 
            request.Username, 
            response.ExpiresAt);
        return Ok(response);
    }

    /// <summary>
    /// Test endpoint to verify authentication
    /// </summary>
    /// <returns>User information from token</returns>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult GetCurrentUser()
    {
        var username = User.Identity?.Name;
        var userId = User.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        _logger.LogInformation("User {Username} accessed /me endpoint", username);

        return Ok(new
        {
            username,
            userId,
            claims = User.Claims.Select(c => new { c.Type, c.Value })
        });
    }
}

