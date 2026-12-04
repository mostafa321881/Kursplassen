using System.Data;
using Kursplassen.Api.Data;
using Kursplassen.Api.DTOs;
using Kursplassen.Api.Exceptions;
using Kursplassen.Api.Models;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace Kursplassen.Api.Services;

public class RegistrationService : IRegistrationService
{
    private readonly AppDbContext _context;

    public RegistrationService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<RegistrationDto> RegisterAsync(
        Guid courseId,
        string participantUserId)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.ReadCommitted);

        // Lock the course row to prevent concurrent overbooking.
        var course = await LockCourseAsync(courseId);

        if (course == null)
        {
            throw new BusinessException(
                "Course not found.",
                StatusCodes.Status404NotFound);
        }

        if (course.Status != CourseStatus.Published)
        {
            throw new BusinessException(
                "Only published courses can accept registrations.",
                StatusCodes.Status409Conflict);
        }

        if (course.StartDate <= DateTime.UtcNow)
        {
            throw new BusinessException(
                "The course has already started.",
                StatusCodes.Status409Conflict);
        }

        // Prevent duplicate active registrations.
        var alreadyRegistered = await _context.Registrations
            .AnyAsync(r =>
                r.CourseId == courseId &&
                r.ParticipantUserId == participantUserId &&
                r.CancelledAtUtc == null);

        if (alreadyRegistered)
        {
            throw new BusinessException(
                "You are already registered for this course.",
                StatusCodes.Status409Conflict);
        }

        // Count active registrations only.
        var activeRegistrations = await _context.Registrations
            .CountAsync(r =>
                r.CourseId == courseId &&
                r.CancelledAtUtc == null);

        if (activeRegistrations >= course.MaxParticipants)
        {
            throw new BusinessException(
                "The course is full.",
                StatusCodes.Status409Conflict);
        }

        var registration = new Registration
        {
            CourseId = courseId,
            ParticipantUserId = participantUserId,
            RegisteredAtUtc = DateTime.UtcNow
        };

        _context.Registrations.Add(registration);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is MySqlException
                  {
                      Number: 1062
                  })
        {
            throw new BusinessException(
                "A conflicting registration already exists.",
                StatusCodes.Status409Conflict);
        }

        await transaction.CommitAsync();

        return MapToDto(registration, course);
    }

    public async Task<List<RegistrationDto>> GetMyRegistrationsAsync(
        string participantUserId)
    {
        var registrations = await _context.Registrations
            .AsNoTracking()
            .Include(r => r.Course)
            .Where(r => r.ParticipantUserId == participantUserId)
            .OrderByDescending(r => r.RegisteredAtUtc)
            .ToListAsync();

        return registrations
            .Select(r => MapToDto(r, r.Course))
            .ToList();
    }

    public async Task<bool> CancelAsync(
        Guid registrationId,
        string participantUserId)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.ReadCommitted);

        // Find the registration without tracking stale data.
        var existingRegistration = await _context.Registrations
            .AsNoTracking()
            .FirstOrDefaultAsync(r =>
                r.Id == registrationId &&
                r.ParticipantUserId == participantUserId);

        if (existingRegistration == null)
            return false;

        // Use the same course locking strategy as registration.
        var course = await LockCourseAsync(
            existingRegistration.CourseId);

        if (course == null)
            return false;

        // Read the registration again after obtaining the lock.
        var registration = await _context.Registrations
            .FirstOrDefaultAsync(r =>
                r.Id == registrationId &&
                r.ParticipantUserId == participantUserId);

        if (registration == null)
            return false;

        // Repeated cancellation requests are safe.
        if (registration.CancelledAtUtc == null)
        {
            registration.CancelledAtUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }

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

    private static RegistrationDto MapToDto(
        Registration registration,
        Course course)
    {
        return new RegistrationDto
        {
            Id = registration.Id,
            CourseId = registration.CourseId,
            CourseTitle = course.Title,
            CourseStartDate = course.StartDate,
            CourseEndDate = course.EndDate,
            CourseLocation = course.Location,
            RegisteredAtUtc = registration.RegisteredAtUtc,
            CancelledAtUtc = registration.CancelledAtUtc,
            IsActive = registration.CancelledAtUtc == null
        };
    }
}