using Kursplassen.Api.Models;
using System.ComponentModel.DataAnnotations;

namespace Kursplassen.Api.DTOs;


public class CreateCourseRequest : IValidatableObject
{
    [Required]
    [StringLength(180)]
    public required string Title { get; set; }
    
    [Required]
    public required string Description { get; set; }
    
    public DateTime StartsAtUtc { get; set; }
    
    public DateTime EndsAtUtc { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartsAtUtc != DateTime.MinValue &&
            EndsAtUtc != DateTime.MinValue &&
            EndsAtUtc <= StartsAtUtc)
        {
            yield return new ValidationResult(
                "End date must be after start date.",
                new[] { nameof(EndsAtUtc) });
        }
        
        if (StartsAtUtc == DateTime.MinValue)
        {
            yield return new ValidationResult(
                "Start date is required.",
                new[] { nameof(StartsAtUtc) });
        }
        
        if (EndsAtUtc == DateTime.MinValue)
        {
            yield return new ValidationResult(
                "End date is required.",
                new[] { nameof(EndsAtUtc) });
        }

        if (string.IsNullOrWhiteSpace(Title))
        {
            yield return new ValidationResult(
                "Title is required",
                new[] { nameof(Title) });
        }
        
        if (string.IsNullOrWhiteSpace(Location))
        {
            yield return new ValidationResult(
                "Location is required",
                new[] { nameof(Location) });
        }
    }
    
    [Required]
    [StringLength(180)]
    public required string Location { get; set; }
    
    [Range(1, uint.MaxValue)]
    public uint Capacity { get; set; }
    
    [EnumDataType(typeof(CourseStatus))]
    public CourseStatus Status { get; set; }
}