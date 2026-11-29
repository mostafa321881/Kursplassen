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
        var courses = await _context.Courses
            .AsNoTracking()
            .ToListAsync();

        return courses.Select(MapToDto).ToList();
    }

    public async Task<CourseDto?> GetCourseByIdAsync(int id)
    {
        var course = await _context.Courses
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        return course == null ? null : MapToDto(course);
    }

    public async Task<CourseDto> CreateCourseAsync(CreateCourseDto dto)
    {
        var course = new Course
        {
            Title = dto.Title,
            Description = dto.Description,
            StartDate = dto.StartDate!.Value,
            EndDate = dto.EndDate!.Value,
            MaxParticipants = dto.MaxParticipants,
            Price = dto.Price
        };

        _context.Courses.Add(course);
        await _context.SaveChangesAsync();

        return MapToDto(course);
    }

    public async Task<bool> UpdateCourseAsync(int id, UpdateCourseDto dto)
    {
        var course = await _context.Courses.FindAsync(id);

        if (course == null)
        {
            return false;
        }

        course.Title = dto.Title;
        course.Description = dto.Description;
        course.StartDate = dto.StartDate!.Value;
        course.EndDate = dto.EndDate!.Value;
        course.MaxParticipants = dto.MaxParticipants;
        course.Price = dto.Price;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteCourseAsync(int id)
    {
        var course = await _context.Courses.FindAsync(id);

        if (course == null)
        {
            return false;
        }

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
            MaxParticipants = course.MaxParticipants,
            Price = course.Price
        };
    }
}