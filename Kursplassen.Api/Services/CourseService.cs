using Kursplassen.Api.Data;
using Kursplassen.Api.DTOs;
using Kursplassen.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Kursplassen.Api.Services;

public class CourseService
{
    private readonly KursplassenDbContext _context;

    public CourseService(KursplassenDbContext context)
    {
        _context = context;
    }
    
    // Status = published
    // StartsAtUtc, later than current UTC time
    public async Task<List<CourseResponse>> GetCoursesAsync()
    {
        var courses = await _context.Courses
            .Where(c => c.Status == CourseStatus.Published && c.StartsAtUtc > DateTime.UtcNow)
            .ToListAsync();
        
        List<CourseResponse> courseResponses = new List<CourseResponse>();

        foreach (Course course in courses)
        {
            CourseResponse response = await ReturnCourseResponse(course);
            courseResponses.Add(response);
        }
        
        return courseResponses;
    }
    
    public async Task<CourseResponse?> GetCourseByIdAsync(Guid courseId)
    {
        var course = await _context.Courses
            .Where(c => c.Id == courseId)
            .FirstOrDefaultAsync();

        if (course == null)
        {
            return null;
        }
        
        CourseResponse response = await ReturnCourseResponse(course);
        
        return response;
    }

    public async Task<CourseResponse> CreateCourseAsync(CreateCourseRequest request, Guid ownerUserId)
    {
        var now = DateTime.UtcNow;
        
        var course = new Course()
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            OwnerUserId = ownerUserId,
            Description = request.Description,
            Location = request.Location,
            StartsAtUtc = request.StartsAtUtc,
            EndsAtUtc = request.EndsAtUtc,
            Capacity = request.Capacity,
            Status = request.Status,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };
        
        _context.Courses.Add(course);
            
        await _context.SaveChangesAsync();
        
        CourseResponse response = await ReturnCourseResponse(course);
        
        return response;
    }

    public async Task<int> CountActiveRegistrationsAsync(Guid courseId)
    {
        return await _context.Registrations.CountAsync(r => 
            r.CourseId == courseId && 
            r.CancelledAtUtc == null);
    }
    
    // Possibly can remove if do not end up using it. 
    public async Task<uint> GetAvailableCoursePlacesAsync(uint capacity, Guid courseId)
    {
        int registered = await CountActiveRegistrationsAsync(courseId);

        long remaining = Math.Max(0, (long)capacity - registered);
        
        return (uint)remaining;
    }

    public async Task<CourseResponse> ReturnCourseResponse(Course course)
    {
        int registeredPlaces = await CountActiveRegistrationsAsync(course.Id);
        long remainingPlaces = Math.Max(0, (long)course.Capacity - registeredPlaces);
        
        var response = new CourseResponse
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description,
            StartsAtUtc = course.StartsAtUtc,
            EndsAtUtc = course.EndsAtUtc,
            Location = course.Location,
            Capacity = course.Capacity,
            Status = course.Status,
            CreatedAtUtc = course.CreatedAtUtc,
            UpdatedAtUtc = course.UpdatedAtUtc,
            RegisteredCount = (uint)registeredPlaces,
            AvailablePlaces = (uint) remainingPlaces
        };

        return response;
    }
}