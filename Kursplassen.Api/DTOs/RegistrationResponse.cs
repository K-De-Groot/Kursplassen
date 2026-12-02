namespace Kursplassen.Api.DTOs;

public class RegistrationResponse
{
    public Guid Id {get; set;}
    
    public Guid CourseId { get; set; }
    
    public Guid ParticipantUserId { get; set; }
    
    public DateTime RegisteredAtUtc { get; set; }
    
    public DateTime? CancelledAtUtc { get; set; }
}