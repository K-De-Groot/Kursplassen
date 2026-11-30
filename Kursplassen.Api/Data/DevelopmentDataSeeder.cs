using Kursplassen.Api.Services;
using Microsoft.EntityFrameworkCore;
using Kursplassen.Api.Models;

namespace Kursplassen.Api.Data;

public class DevelopmentDataSeeder
{
    private readonly KursplassenDbContext _context;
    private readonly PasswordService _passwordService;

    public DevelopmentDataSeeder(KursplassenDbContext context,  PasswordService passwordService)
    {
        _context = context;
        _passwordService = passwordService;
    }

    public async Task SeedAsync()
    {
        // User Data
        await AddTestUserAsync("ida@example.com", "Ida Hansen", UserRole.Instructor);
        await AddTestUserAsync("omar@example.com", "Omar Ali", UserRole.Instructor);
        await AddTestUserAsync("nora@example.com", "Nora Berg", UserRole.Participant);
        await AddTestUserAsync("emil@example.com", "Emil Olsen", UserRole.Participant);
        await AddTestUserAsync("sara@example.com", "Sara Nilsen", UserRole.Participant);
        await AddTestUserAsync("jonas@example.com", "Jonas Lund", UserRole.Participant);
        
        var ida = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == "ida@example.com");

        if (ida == null)
        {
            throw new InvalidOperationException("Test instructor Ida Hansen was not found.");
        }
        
        var omar = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == "omar@example.com");

        if (omar == null)
        {
            throw new InvalidOperationException("Test instructor Omar Ali was not found.");
        }
        
        // Course Data
        var pythonCourseId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        
        await AddTestCourseAsync(pythonCourseId, ida.Id, "Introduction to Python",
            "A course on introduction to python", "Sandefjord, room A", 
            new DateTime(2026, 12, 15, 9, 0, 0, DateTimeKind.Utc), 
            new DateTime(2026, 12, 15, 14, 0, 0, DateTimeKind.Utc), 
            12, CourseStatus.Published);
        
        var sqlCourseId = Guid.Parse("22222222-2222-2222-2222-222222222222");
        
        await AddTestCourseAsync(sqlCourseId, omar.Id, "Introduction to SQL",
            "A course on introduction to sql", "Online", 
            new DateTime(2026, 12, 16, 9, 0, 0, DateTimeKind.Utc), 
            new DateTime(2026, 12, 16, 12, 0, 0, DateTimeKind.Utc), 
            2, CourseStatus.Published);

        var restApiCourseId = Guid.Parse("33333333-3333-3333-3333-333333333333");
        
        await AddTestCourseAsync(restApiCourseId, ida.Id, "REST APIs with ASP.NET Core",
            "A course on REST APIs with ASP.NET Core", "Sandefjord, room B", 
            new DateTime(2026, 12, 17, 9, 0, 0, DateTimeKind.Utc), 
            new DateTime(2026, 12, 17, 15, 0, 0, DateTimeKind.Utc), 
            10, CourseStatus.Draft);
        
        var gitCourseId = Guid.Parse("44444444-4444-4444-4444-444444444444");
        
        await AddTestCourseAsync(gitCourseId, omar.Id, "Git and GitHub",
            "A course on Git and GitHub", "Online", 
            new DateTime(2026, 12, 18, 9, 0, 0, DateTimeKind.Utc), 
            new DateTime(2026, 12, 18, 12, 0, 0, DateTimeKind.Utc), 
            8, CourseStatus.Cancelled);
        
        var dockerCourseId = Guid.Parse("55555555-5555-5555-5555-555555555555");
        
        await AddTestCourseAsync(dockerCourseId, omar.Id, "Docker for Developers",
            "A course on docker for developers", "Sandefjord, room A", 
            new DateTime(2026, 11, 10, 9, 0, 0, DateTimeKind.Utc), 
            new DateTime(2026, 11, 10, 14, 0, 0, DateTimeKind.Utc), 
            10, CourseStatus.Published);
        
        var securityWebAppCourseId = Guid.Parse("66666666-6666-6666-6666-666666666666");
        
        await AddTestCourseAsync(securityWebAppCourseId, ida.Id, "Security in Web Applications",
            "A course on security in web applications", "Online", 
            new DateTime(2026, 12, 21, 9, 0, 0, DateTimeKind.Utc), 
            new DateTime(2026, 12, 21, 13, 0, 0, DateTimeKind.Utc), 
            6, CourseStatus.Published);
        
        // Registration Data
        var nora = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == "nora@example.com");

        if (nora == null)
        {
            throw new InvalidOperationException("Test participant Nora Berg was not found.");
        }
        
        var emil = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == "emil@example.com");

        if (emil == null)
        {
            throw new InvalidOperationException("Test participant Emil Olsen was not found.");
        }
        
        var sara = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == "sara@example.com");

        if (sara == null)
        {
            throw new InvalidOperationException("Test participant Sara Nilsen was not found.");
        }
        
        var jonas = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == "jonas@example.com");

        if (jonas == null)
        {
            throw new InvalidOperationException("Test participant Jonas Lund was not found.");
        }

        await AddTestRegistrationAsync(pythonCourseId, nora.Id, false);
        
        await AddTestRegistrationAsync(pythonCourseId, emil.Id, false);
        
        await AddTestRegistrationAsync(sqlCourseId, nora.Id, false);
        
        await AddTestRegistrationAsync(sqlCourseId, sara.Id, false);
        
        await AddTestRegistrationAsync(securityWebAppCourseId, jonas.Id, true);
    }

    private async Task AddTestUserAsync(string email, string displayName, UserRole role)
    {
        bool userExists = await _context.Users
            .AnyAsync(u => u.Email == email);

        if (userExists)
        {
            return;
        }
        
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            DisplayName = displayName,
            Role = role,
            CreatedAtUtc = DateTime.UtcNow,
            PasswordHash = string.Empty
        };
            
        user.PasswordHash = _passwordService.HashPassword(user, "TestPassword123!");
            
        _context.Users.Add(user);
            
        await _context.SaveChangesAsync();
    }

    private async Task AddTestCourseAsync(Guid courseId, Guid ownerUserId, string title, string description, 
        string location, DateTime startsAtUtc, DateTime endsAtUtc, uint capacity, CourseStatus status)
    {
        bool courseExists = await _context.Courses
            .AnyAsync(c => c.Id == courseId);
        
        if (courseExists)
        {
            return;
        }

        var now = DateTime.UtcNow;
        
        var course = new Course
        {
            Id = courseId,
            OwnerUserId = ownerUserId,
            Title = title,
            Description = description,
            Location = location,
            StartsAtUtc = startsAtUtc,
            EndsAtUtc = endsAtUtc,
            Capacity = capacity,
            Status = status,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };
        
        _context.Courses.Add(course);
            
        await _context.SaveChangesAsync();
    }
    
    private async Task AddTestRegistrationAsync(Guid courseId, Guid participantUserId, bool isCancelled)
    {
        bool registrationExists = await _context.Registrations
            .AnyAsync(r => r.CourseId == courseId && 
                           r.ParticipantUserId == participantUserId);
        
        if (registrationExists == true)
        {
            return;
        }

        var registration = new Registration
        {
            Id = Guid.NewGuid(),
            CourseId = courseId,
            ParticipantUserId = participantUserId,
            RegisteredAtUtc = DateTime.UtcNow
        };
        
        if (isCancelled)
        {
            registration.CancelledAtUtc = DateTime.UtcNow;
            registration.ActiveParticipantUserId = null;
        }
        else
        {
            registration.ActiveParticipantUserId = participantUserId;
        }
        
        _context.Registrations.Add(registration);
            
        await _context.SaveChangesAsync();
    }
}