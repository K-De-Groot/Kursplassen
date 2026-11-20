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

// CAPACITY: uint - not regular int. Will also need validation to stop it from being less than 1. ust be at least 1.
// TITLE: string and needs to be a required value. Need to do validation to prevent empty string or string contanng only spaces
// StartsAtUtc	When the course begins - DATETIME
// EndsAtUtc	When the course finishes
// CreatedAtUtc	When the course was created 
// UpdatedAtUtc	When the course was last modified 
//      Must compare course's start time with the current time. If the course has already started, the registration should be rejected according to your exam's business rules.
//      Also need to consider invalid curse dates, end date must be after start date
// Id is the primary key. It identifies a specific course.
// OwnerUserId is a foreign key. It identifies the user who owns the course.
// STATUS:     


// Type	Description
// DateTime	Represents a date and time, with a Kind indicating UTC, local or unspecified
// DateTimeOffset	Represents a date and time together with its UTC offset

// C# type	Consideration
// Guid	Strongly typed identifier; needs an appropriate EF Core/MySQL mapping
// string	Can represent a 36-character UUID but needs additional format validation


// ICollection<Book>