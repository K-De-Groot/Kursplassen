namespace Kursplassen.Api.DTOs;

public class MyRegistrationResponse
{
    public Guid Id { get; set; }
    
    public Guid CourseId { get; set; }
    
    public required string CourseTitle {get; set;}
    
    public DateTime StartsAtUtc {get; set;}
    
    public required string Location {get; set;}
    
    public DateTime RegisteredAtUtc { get; set; }
    
    public DateTime? CancelledAtUtc { get; set; }
}