using Kursplassen.Api.Data;
using Kursplassen.Api.DTOs;
using Kursplassen.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Kursplassen.Api.Services;

public class CourseService : ICourseService
{
    private readonly AppDbContext _context;

    public CourseService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CourseDto>> GetCoursesAsync()
    {
        var now = DateTime.UtcNow;

        var courses = await _context.Courses
            .AsNoTracking()
            .Where(c =>
                c.Status == CourseStatus.Published &&
                c.StartDate > now)
            .OrderBy(c => c.StartDate)
            .ToListAsync();

        return courses.Select(MapToDto).ToList();
    }

    public async Task<List<CourseDto>> GetMyCoursesAsync(
        string instructorId)
    {
        var courses = await _context.Courses
            .AsNoTracking()
            .Where(c => c.InstructorId == instructorId)
            .OrderBy(c => c.StartDate)
            .ToListAsync();

        return courses.Select(MapToDto).ToList();
    }

    public async Task<CourseDto?> GetCourseByIdAsync(
        Guid id, string? instructorId = null)
    {
        var course = await _context.Courses
            .AsNoTracking()
            .FirstOrDefaultAsync(c =>
                c.Id == id &&
                (c.Status == CourseStatus.Published ||
                 (instructorId != null &&
                  c.InstructorId == instructorId)));

        return course == null ? null : MapToDto(course);
    }

    public async Task<CourseDto> CreateCourseAsync(
        CreateCourseDto dto, string instructorId)
    {
        var now = DateTime.UtcNow;

        var course = new Course
        {
            Title = dto.Title,
            Description = dto.Description,
            StartDate = dto.StartDate!.Value.UtcDateTime,
            EndDate = dto.EndDate!.Value.UtcDateTime,
            Location = dto.Location.Trim(),
            MaxParticipants = dto.MaxParticipants,
            Status = dto.Status,
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
            InstructorId = instructorId
        };

        _context.Courses.Add(course);
        await _context.SaveChangesAsync();

        return MapToDto(course);
    }

    public async Task<bool> UpdateCourseAsync(
        Guid id, UpdateCourseDto dto, string instructorId)
    {
        var course = await _context.Courses
            .FirstOrDefaultAsync(c =>
                c.Id == id &&
                c.InstructorId == instructorId);

        if (course == null)
            return false;

        course.Title = dto.Title;
        course.Description = dto.Description;
        course.StartDate = dto.StartDate!.Value.UtcDateTime;
        course.EndDate = dto.EndDate!.Value.UtcDateTime;
        course.Location = dto.Location.Trim();
        course.MaxParticipants = dto.MaxParticipants;
        course.Status = dto.Status!.Value;

        // Record the latest course update in UTC.
        course.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteCourseAsync(
        Guid id, string instructorId)
    {
        var course = await _context.Courses
            .FirstOrDefaultAsync(c =>
                c.Id == id &&
                c.InstructorId == instructorId);

        if (course == null)
            return false;

        _context.Courses.Remove(course);
        await _context.SaveChangesAsync();

        return true;
    }

    private static CourseDto MapToDto(Course course)
    {
        return new CourseDto
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description,
            StartDate = course.StartDate,
            EndDate = course.EndDate,
            Location = course.Location,
            MaxParticipants = course.MaxParticipants,
            Status = course.Status
        };
    }
}