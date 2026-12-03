namespace Kursplassen.Api.Models;

public class Course
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public string Location { get; set; } = string.Empty;

    public int MaxParticipants { get; set; }

    public CourseStatus Status { get; set; } = CourseStatus.Draft;

    // Course timestamps
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    // Course ownership
    public string InstructorId { get; set; } = string.Empty;

    public ApplicationUser Instructor { get; set; } = null!;
}