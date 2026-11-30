using System.ComponentModel.DataAnnotations;

namespace Kursplassen.Api.DTOs;

public class LoginRequest
{
    [Required]
    [EmailAddress]
    public required string Email { get; set; }
    
    [Required]
    public required string Password { get; set; }
}