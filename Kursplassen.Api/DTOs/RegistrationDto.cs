namespace Kursplassen.Api.DTOs;

public class RegistrationDto
{
    public Guid Id { get; set; }

    public Guid CourseId { get; set; }

    public string CourseTitle { get; set; } = string.Empty;

    public DateTime CourseStartDate { get; set; }

    public DateTime CourseEndDate { get; set; }

    public string CourseLocation { get; set; } = string.Empty;

    public DateTime RegisteredAtUtc { get; set; }

    public DateTime? CancelledAtUtc { get; set; }

    public bool IsActive { get; set; }
}