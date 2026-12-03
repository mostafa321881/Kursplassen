namespace Kursplassen.Api.Models;

public class Registration
{
    public Guid Id { get; set; } = Guid.NewGuid();

    // Course relationship
    public Guid CourseId { get; set; }

    public Course Course { get; set; } = null!;

    // Participant relationship
    public string ParticipantUserId { get; set; } = string.Empty;

    public ApplicationUser Participant { get; set; } = null!;

    // Registration timestamps
    public DateTime RegisteredAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? CancelledAtUtc { get; set; }

    // Used to prevent duplicate active registrations
    public string? ActiveParticipantUserId { get; private set; }
}