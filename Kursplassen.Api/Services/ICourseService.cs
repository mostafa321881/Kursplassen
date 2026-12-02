using Kursplassen.Api.DTOs;

namespace Kursplassen.Api.Services;

public interface ICourseService
{
    Task<List<CourseDto>> GetCoursesAsync();

    Task<List<CourseDto>> GetMyCoursesAsync(
        string instructorId);

    Task<CourseDto?> GetCourseByIdAsync(
        int id, string? instructorId = null);

    Task<CourseDto> CreateCourseAsync(
        CreateCourseDto dto, string instructorId);

    Task<bool> UpdateCourseAsync(
        int id, UpdateCourseDto dto, string instructorId);

    Task<bool> DeleteCourseAsync(
        int id, string instructorId);
}