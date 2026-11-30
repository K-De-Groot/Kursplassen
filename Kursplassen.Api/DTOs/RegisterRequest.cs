using System.ComponentModel.DataAnnotations;

namespace Kursplassen.Api.DTOs;

public class RegisterRequest
{
    [Required] 
    [EmailAddress]
    public required string Email { get; set; }
    
    [Required]
    [MinLength(12)]
    public required string Password { get; set; }
    
    [Required]
    [StringLength(100)]
    public required string DisplayName { get; set; }
}