namespace Kursplassen.Api.Models;

public class User
{
    public Guid Id { get; set; }
    public required string Email {get; set; }
    public required string PasswordHash { get; set; }
    public required string DisplayName { get; set; }
    public UserRole Role { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public enum UserRole
{
    Participant,
    Instructor
}

// Course → User: A single User navigation property.
// User → Courses: An ICollection<Course> navigation property.