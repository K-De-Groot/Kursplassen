using Kursplassen.Api.Models;

namespace Kursplassen.Api.DTOs;


public class CourseResponse
{
    public Guid Id { get; set; }

    public required string Title { get; set; }

    public required string Description { get; set; }
    
    public DateTime StartsAtUtc { get; set; }
    
    public DateTime EndsAtUtc { get; set; }

    public required string Location { get; set; }
    
    public uint Capacity { get; set; }
    
    public CourseStatus Status { get; set; }
    
    public DateTime CreatedAtUtc { get; set; }
    
    public DateTime UpdatedAtUtc { get; set; }
    
    public uint RegisteredCount { get; set; }
    
    public uint AvailablePlaces { get; set; }
}