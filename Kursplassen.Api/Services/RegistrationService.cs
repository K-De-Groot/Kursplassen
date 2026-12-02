using Kursplassen.Api.Data;
using Kursplassen.Api.DTOs;
using Kursplassen.Api.Exceptions;
using Kursplassen.Api.Models;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Kursplassen.Api.Services;

public class RegistrationService
{
    private readonly KursplassenDbContext _context;

    public RegistrationService(KursplassenDbContext context)
    {
        _context = context;
    }

    public async Task<RegistrationResponse> RegisterForCourseAsync(Guid courseId, Guid participantUserId)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted);
        
        var courses = await _context.Courses
                    .FromSqlInterpolated($"SELECT * FROM courses WHERE id = {courseId} FOR UPDATE")
                    .ToListAsync();
        
        var course = courses.FirstOrDefault();
        
        if (course == null)
        {
            throw new CourseNotFoundException("Course not found.");
        }

        if (course.Status != CourseStatus.Published)
        {
            throw new RegistrationConflictException("Registration is only available for published courses.");
        }

        if (course.StartsAtUtc <= DateTime.UtcNow)
        {
            throw new RegistrationConflictException("Registration is only available before the course begins.");
        }
        
        bool alreadyRegistered = await _context.Registrations.AnyAsync(
            r => r.CourseId == courseId 
                 && r.ActiveParticipantUserId == participantUserId
                 && r.CancelledAtUtc == null);
        
        if (alreadyRegistered)
        {
            throw new RegistrationConflictException("Participant is already registered for this course.");
        }
        
        int activeRegistrations = await CountActiveRegistrationsAsync(courseId);

        if (activeRegistrations >= course.Capacity)
        {
            throw new RegistrationConflictException("Course is full. Unable to register.");
        }
        
        var registration = new Registration
        {
            Id = Guid.NewGuid(),
            CourseId = course.Id,
            ParticipantUserId =  participantUserId,
            RegisteredAtUtc =  DateTime.UtcNow,
            CancelledAtUtc = null,
            ActiveParticipantUserId = participantUserId
        };

        _context.Registrations.Add(registration);
        
        await _context.SaveChangesAsync();
        
        await transaction.CommitAsync();

        return new RegistrationResponse
        {
            Id = registration.Id,
            CourseId = registration.CourseId,
            ParticipantUserId = registration.ParticipantUserId,
            RegisteredAtUtc = registration.RegisteredAtUtc,
            CancelledAtUtc = registration.CancelledAtUtc
        };
    }
    
    public async Task<int> CountActiveRegistrationsAsync(Guid courseId)
    {
        return await _context.Registrations.CountAsync(r => 
            r.CourseId == courseId && 
            r.CancelledAtUtc == null);
    }
}