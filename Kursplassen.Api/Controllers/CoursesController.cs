using Kursplassen.Api.Services;
using Microsoft.AspNetCore.Mvc;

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
}