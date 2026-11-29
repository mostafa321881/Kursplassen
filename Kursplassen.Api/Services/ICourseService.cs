using Kursplassen.Api.DTOs;

namespace Kursplassen.Api.Services;

public interface ICourseService
{
    Task<List<CourseDto>> GetCoursesAsync();

    Task<CourseDto?> GetCourseByIdAsync(int id);

    Task<CourseDto> CreateCourseAsync(CreateCourseDto dto);

    Task<bool> UpdateCourseAsync(int id, UpdateCourseDto dto);

    Task<bool> DeleteCourseAsync(int id);
}