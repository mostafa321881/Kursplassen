using Kursplassen.Api.DTOs;

namespace Kursplassen.Api.Services;

public interface ICourseService
{
    Task<List<CourseDto>> GetCoursesAsync();

    Task<CourseDto?> GetCourseByIdAsync(int id);

    Task<CourseDto> CreateCourseAsync(
        CreateCourseDto dto, string instructorId);

    Task<bool> UpdateCourseAsync(
        int id, UpdateCourseDto dto, string instructorId);

    Task<bool> DeleteCourseAsync(
        int id, string instructorId);
}