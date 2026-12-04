using Kursplassen.Api.Models;

namespace Kursplassen.Api.DTOs;

public class CourseDto
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public string Location { get; set; } = string.Empty;

    public int MaxParticipants { get; set; }

    public CourseStatus Status { get; set; }

    public int ActiveRegistrations { get; set; }

    public int AvailableSeats =>
        Math.Max(0, MaxParticipants - ActiveRegistrations);
}