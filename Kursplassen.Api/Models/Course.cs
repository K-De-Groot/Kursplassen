namespace Kursplassen.Api.Models;

public class Course
{
    public Guid Id { get; set; }
    public Guid OwnerUserId { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public DateTime StartsAtUtc { get; set; }
    public DateTime EndsAtUtc { get; set; }
    public required string Location { get; set; }
    public uint Capacity { get; set; }
    public CourseStatus Status { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}

public enum CourseStatus
{
    Draft,
    Published,
    Cancelled
}