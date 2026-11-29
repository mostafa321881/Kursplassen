using Microsoft.AspNetCore.Mvc;
using Kursplassen.Api.DTOs;
using Kursplassen.Api.Services;

namespace Kursplassen.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly ICourseService _courseService;

    public CoursesController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    // GET: api/courses
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CourseDto>>> GetCourses()
    {
        var courses = await _courseService.GetCoursesAsync();

        return Ok(courses);
    }

    // GET: api/courses/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CourseDto>> GetCourse(int id)
    {
        var course = await _courseService.GetCourseByIdAsync(id);

        if (course == null)
        {
            return NotFound();
        }

        return Ok(course);
    }

    // POST: api/courses
    [HttpPost]
    public async Task<ActionResult<CourseDto>> CreateCourse(
        CreateCourseDto createCourseDto)
    {
        var course = await _courseService.CreateCourseAsync(
            createCourseDto);

        return CreatedAtAction(
            nameof(GetCourse),
            new { id = course.Id },
            course);
    }

    // PUT: api/courses/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateCourse(
        int id, UpdateCourseDto updateCourseDto)
    {
        var updated = await _courseService.UpdateCourseAsync(
            id, updateCourseDto);

        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

    // DELETE: api/courses/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCourse(int id)
    {
        var deleted = await _courseService.DeleteCourseAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}