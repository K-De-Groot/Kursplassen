using Kursplassen.Api.Data;
using Kursplassen.Api.DTOs;
using Kursplassen.Api.Exceptions;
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

    public async Task<CourseResponse> UpdateCourseAsync(UpdateCourseRequest request, Guid instructorUserId, Guid courseId)
    {
        var course = await _context.Courses
            .FirstOrDefaultAsync(c => c.Id == courseId);
        
        if (course == null)
        {
            throw new CourseNotFoundException("Course not found.");
        }

        if (course.OwnerUserId != instructorUserId)
        {
            throw new CourseForbiddenException("Only the instructor who owns the course can update it.");
        }

        int activeRegistrations = await CountActiveRegistrationsAsync(courseId);

        if (activeRegistrations > request.Capacity)
        {
            throw new CourseCapacityException(
                "Invalid capacity. Capacity cannot be less than number of active participants.");
        }

        course.Title = request.Title;
        course.Description = request.Description;
        course.Location = request.Location;
        course.StartsAtUtc = request.StartsAtUtc;
        course.EndsAtUtc = request.EndsAtUtc;
        course.Capacity = request.Capacity;
        course.Status = request.Status;
        course.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        
        CourseResponse response = await ReturnCourseResponse(course);
        
        return response;
    }

    public async Task DeleteCourseAsync(Guid courseId, Guid instructorUserId)
    {
        var course = await _context.Courses
            .FirstOrDefaultAsync(c => c.Id == courseId);
        
        if (course == null)
        {
            throw new CourseNotFoundException("Course not found.");
        }

        if (course.OwnerUserId != instructorUserId)
        {
            throw new CourseForbiddenException("Only the instructor who owns the course can delete it.");
        }
        
        int activeRegistrations = await CountActiveRegistrationsAsync(courseId);
        
        if (activeRegistrations > 0)
        {
            throw new CourseCapacityException(
                "Cannot delete a course with active registrations.");
        }
        
        var cancelledRegistrations = await _context.Registrations
            .Where(r => r.CourseId == courseId && r.CancelledAtUtc != null)
            .ToListAsync();
        
        _context.Registrations.RemoveRange(cancelledRegistrations);
        _context.Courses.Remove(course);

        await _context.SaveChangesAsync();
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