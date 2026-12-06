using Microsoft.AspNetCore.Mvc;
using Kursplassen.Api.Services;
using Kursplassen.Api.DTOs;
using Kursplassen.Api.Exceptions;
using Microsoft.AspNetCore.RateLimiting;

namespace Kursplassen.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    
    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> RegisterAsync([FromBody] RegisterRequest request)
    {
        try
        {
            await _authService.RegisterAsync(request);
            
            return StatusCode(201);
        }
        catch (EmailAlreadyExistsException e)
        {
            return Conflict(e.Message);
        }
    }

    [HttpPost("login")]
    [EnableRateLimiting("login")]
    public async Task<IActionResult> LoginAsync([FromBody] LoginRequest request)
    {
        try
        {
            string token  = await _authService.LoginAsync(request);
            
            return Ok(new { token });
        }
        catch (InvalidCredentialsException e)
        {
            return Unauthorized(e.Message);
        }
    }
}