using Kursplassen.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Kursplassen.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class RegistrationsController : ControllerBase
{
    private readonly RegistrationService _registrationService;
    
    public RegistrationsController(RegistrationService registrationService)
    {
        _registrationService = registrationService;
    }

    [HttpGet("mine")]
    [Authorize(Roles = "Participant")]
    public async Task<IActionResult> GetRegistrationsAsync()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        
        if (userIdClaim == null)
        {
            return Unauthorized();
        }

        if (!Guid.TryParse(userIdClaim.Value, out Guid participantUserId))
        {
            return Unauthorized();
        }

        var registrations = await _registrationService.GetMyRegistrationsAsync(participantUserId);

        return Ok(registrations);
    }

    [HttpDelete("{registrationId:guid}")]
    [Authorize(Roles = "Participant")]
    public async Task<IActionResult> CancelRegistrationsAsync(Guid registrationId)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        
        if (userIdClaim == null)
        {
            return Unauthorized();
        }

        if (!Guid.TryParse(userIdClaim.Value, out Guid participantUserId))
        {
            return Unauthorized();
        }

        await _registrationService.CancelMyRegistrationAsync(registrationId, participantUserId);

        return NoContent();
    }
}