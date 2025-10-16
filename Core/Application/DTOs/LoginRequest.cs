using System.ComponentModel.DataAnnotations;

namespace Core.Application.DTOs;

/// <summary>
/// Login request DTO
/// </summary>
public record LoginRequest
{
    [Required(ErrorMessage = "El nombre de usuario es requerido")]
    public string Username { get; init; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es requerida")]
    public string Password { get; init; } = string.Empty;
}

