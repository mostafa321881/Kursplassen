using System.Data;
using Kursplassen.Api.Data;
using Kursplassen.Api.DTOs;
using Kursplassen.Api.Exceptions;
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

        return await ProjectCourses(
                _context.Courses
                    .AsNoTracking()
                    .Where(c =>
                        c.Status == CourseStatus.Published &&
                        c.StartDate > now)
                    .OrderBy(c => c.StartDate))
            .ToListAsync();
    }

    public async Task<List<CourseDto>> GetMyCoursesAsync(
        string instructorId)
    {
        return await ProjectCourses(
                _context.Courses
                    .AsNoTracking()
                    .Where(c => c.InstructorId == instructorId)
                    .OrderBy(c => c.StartDate))
            .ToListAsync();
    }

    public async Task<CourseDto?> GetCourseByIdAsync(
        Guid id, string? instructorId = null)
    {
        return await ProjectCourses(
                _context.Courses
                    .AsNoTracking()
                    .Where(c =>
                        c.Id == id &&
                        (c.Status == CourseStatus.Published ||
                         (instructorId != null &&
                          c.InstructorId == instructorId))))
            .FirstOrDefaultAsync();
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

        return new CourseDto
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description,
            StartDate = course.StartDate,
            EndDate = course.EndDate,
            Location = course.Location,
            MaxParticipants = course.MaxParticipants,
            Status = course.Status,
            ActiveRegistrations = 0
        };
    }

    public async Task<bool> UpdateCourseAsync(
        Guid id, UpdateCourseDto dto, string instructorId)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.ReadCommitted);

        var course = await LockCourseAsync(id);

        if (course == null ||
            course.InstructorId != instructorId)
        {
            return false;
        }

        var activeRegistrations = await _context.Registrations
            .CountAsync(r =>
                r.CourseId == id &&
                r.CancelledAtUtc == null);

        if (dto.MaxParticipants < activeRegistrations)
        {
            throw new BusinessException(
                "Course capacity cannot be lower than the number of active registrations.",
                StatusCodes.Status409Conflict);
        }

        course.Title = dto.Title;
        course.Description = dto.Description;
        course.StartDate = dto.StartDate!.Value.UtcDateTime;
        course.EndDate = dto.EndDate!.Value.UtcDateTime;
        course.Location = dto.Location.Trim();
        course.MaxParticipants = dto.MaxParticipants;
        course.Status = dto.Status!.Value;
        course.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return true;
    }

    public async Task<bool> DeleteCourseAsync(
        Guid id, string instructorId)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.ReadCommitted);

        var course = await LockCourseAsync(id);

        if (course == null ||
            course.InstructorId != instructorId)
        {
            return false;
        }

        var hasActiveRegistrations =
            await _context.Registrations.AnyAsync(r =>
                r.CourseId == id &&
                r.CancelledAtUtc == null);

        if (hasActiveRegistrations)
        {
            throw new BusinessException(
                "A course with active registrations cannot be deleted.",
                StatusCodes.Status409Conflict);
        }

        // Remove cancelled registrations before deleting
        // the course because the foreign key uses Restrict.
        await _context.Registrations
            .Where(r =>
                r.CourseId == id &&
                r.CancelledAtUtc != null)
            .ExecuteDeleteAsync();

        _context.Courses.Remove(course);

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return true;
    }

    private async Task<Course?> LockCourseAsync(Guid courseId)
    {
        var courses = await _context.Courses
            .FromSqlInterpolated(
                $"SELECT * FROM `courses` WHERE `id` = {courseId.ToString()} FOR UPDATE")
            .ToListAsync();

        return courses.SingleOrDefault();
    }

    private IQueryable<CourseDto> ProjectCourses(
        IQueryable<Course> courses)
    {
        return courses.Select(course => new CourseDto
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description,
            StartDate = course.StartDate,
            EndDate = course.EndDate,
            Location = course.Location,
            MaxParticipants = course.MaxParticipants,
            Status = course.Status,

            ActiveRegistrations = _context.Registrations
                .Count(r =>
                    r.CourseId == course.Id &&
                    r.CancelledAtUtc == null)
        });
    }
}