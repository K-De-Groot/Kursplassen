using Kursplassen.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Kursplassen.Api.DTOs;
using System.Security.Claims;

namespace Kursplassen.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class CoursesController : ControllerBase
{
    private readonly CourseService _courseService;
    private readonly RegistrationService _registrationService;
    
    public CoursesController(CourseService courseService, RegistrationService registrationService)
    {
        _courseService = courseService;
        _registrationService = registrationService;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetCoursesAsync()
    {
        var courses = await _courseService.GetCoursesAsync();
        return Ok(courses);
    }
    
    [HttpGet("{courseId}")]
    public async Task<IActionResult> GetCourseByIdAsync(Guid courseId)
    {
        var course = await _courseService.GetCourseByIdAsync(courseId);
        
        if (course == null)
        {
            return NotFound();
        }
        
        return Ok(course);
    }

    [HttpPost]
    [Authorize(Roles = "Instructor")]
    public async Task<IActionResult> CreateCourseAsync([FromBody] CreateCourseRequest request)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null)
        {
            return Unauthorized();
        }

        if (!Guid.TryParse(userIdClaim.Value, out Guid ownerUserId))
        {
            return Unauthorized();
        }
        
        var course = await _courseService.CreateCourseAsync(request, ownerUserId);
        
        return CreatedAtAction(
            "GetCourseById",
            new {courseId = course.Id},
            course);
    }

    [HttpPost("{courseId}/registrations")]
    [Authorize(Roles = "Participant")]
    public async Task<IActionResult> RegisterForCourseAsync(Guid courseId)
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

        var registration = await _registrationService.RegisterForCourseAsync(courseId, participantUserId);

        return StatusCode(201, registration);
    }
    
    
    [HttpPut("{courseId}")]
    [Authorize(Roles = "Instructor")]
    public async Task<IActionResult> UpdateCourseAsync(Guid courseId, [FromBody] UpdateCourseRequest request)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null)
        {
            return Unauthorized();
        }

        if (!Guid.TryParse(userIdClaim.Value, out Guid instructorUserId))
        {
            return Unauthorized();
        }

        var course = await _courseService.UpdateCourseAsync(request, instructorUserId, courseId);
        
        return Ok(course);
    }

    [HttpDelete("{courseId}")]
    [Authorize(Roles = "Instructor")]
    public async Task<IActionResult> DeleteCourseAsync(Guid courseId)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null)
        {
            return Unauthorized();
        }

        if (!Guid.TryParse(userIdClaim.Value, out Guid instructorUserId))
        {
            return Unauthorized();
        }

        await _courseService.DeleteCourseAsync(courseId, instructorUserId);
        
        return NoContent();
    }
}