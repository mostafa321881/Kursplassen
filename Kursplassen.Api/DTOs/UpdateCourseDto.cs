using System.ComponentModel.DataAnnotations;
using Kursplassen.Api.Models;

namespace Kursplassen.Api.DTOs;

public class UpdateCourseDto : IValidatableObject
{
    [Required]
    [StringLength(180)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required]
    public DateTimeOffset? StartDate { get; set; }

    [Required]
    public DateTimeOffset? EndDate { get; set; }

    [Required]
    [StringLength(180)]
    public string Location { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int MaxParticipants { get; set; }

    [Required]
    [EnumDataType(typeof(CourseStatus))]
    public CourseStatus? Status { get; set; }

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