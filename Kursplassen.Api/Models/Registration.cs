namespace Kursplassen.Api.Models;

public class Registration
{
    public Guid Id { get; set; }
    public Guid CourseId { get; set; }
    public Guid ParticipantUserId { get; set; }
    public DateTime RegisteredAtUtc { get; set; }
    public DateTime? CancelledAtUtc { get; set; }
    public Guid? ActiveParticipantUserId { get; set; }
}

// When a participant cancels a registration, the original registration date should remain unchanged.