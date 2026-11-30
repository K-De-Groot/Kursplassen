using Kursplassen.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Kursplassen.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class CoursesController : ControllerBase
{
    private readonly CourseService _courseService;
    
    public CoursesController(CourseService courseService)
    {
        _courseService = courseService;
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
}