using System.ComponentModel.DataAnnotations;
using Kursplassen.Api.Models;

namespace Kursplassen.Api.DTOs;

public class CreateCourseDto : IValidatableObject
{
    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required]
    public DateTimeOffset? StartDate { get; set; }

    [Required]
    public DateTimeOffset? EndDate { get; set; }

    [Required]
    [StringLength(200)]
    public string Location { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int MaxParticipants { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal Price { get; set; }

    [EnumDataType(typeof(CourseStatus))]
    public CourseStatus Status { get; set; } = CourseStatus.Draft;

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (StartDate.HasValue && EndDate.HasValue
                               && EndDate.Value <= StartDate.Value)
        {
            yield return new ValidationResult(
                "End date must be after start date.",
                new[] { nameof(EndDate) });
        }
    }
}