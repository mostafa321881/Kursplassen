namespace Kursplassen.Api.Models;

public class Course
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public int MaxParticipants { get; set; }

    public decimal Price { get; set; }

    // Course ownership
    public string InstructorId { get; set; } = string.Empty;

    public ApplicationUser Instructor { get; set; } = null!;
}