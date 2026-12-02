using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Kursplassen.Api.Constants;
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

    // GET: api/courses/mine
    [Authorize(Roles = UserRoles.Instructor)]
    [HttpGet("mine")]
    public async Task<ActionResult<IEnumerable<CourseDto>>> GetMyCourses()
    {
        var instructorId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(instructorId))
        {
            return Unauthorized();
        }

        var courses = await _courseService.GetMyCoursesAsync(
            instructorId);

        return Ok(courses);
    }

    // GET: api/courses/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CourseDto>> GetCourse(int id)
    {
        string? instructorId = null;

        if (User.Identity?.IsAuthenticated == true &&
            User.IsInRole(UserRoles.Instructor))
        {
            instructorId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);
        }

        var course = await _courseService.GetCourseByIdAsync(
            id, instructorId);

        if (course == null)
        {
            return NotFound();
        }

        return Ok(course);
    }

    // POST: api/courses
    [Authorize(Roles = UserRoles.Instructor)]
    [HttpPost]
    public async Task<ActionResult<CourseDto>> CreateCourse(
        CreateCourseDto createCourseDto)
    {
        var instructorId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(instructorId))
        {
            return Unauthorized();
        }

        var course = await _courseService.CreateCourseAsync(
            createCourseDto, instructorId);

        return CreatedAtAction(
            nameof(GetCourse),
            new { id = course.Id },
            course);
    }

    // PUT: api/courses/1
    [Authorize(Roles = UserRoles.Instructor)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateCourse(
        int id, UpdateCourseDto updateCourseDto)
    {
        var instructorId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(instructorId))
        {
            return Unauthorized();
        }

        var updated = await _courseService.UpdateCourseAsync(
            id, updateCourseDto, instructorId);

        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

    // DELETE: api/courses/1
    [Authorize(Roles = UserRoles.Instructor)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCourse(int id)
    {
        var instructorId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(instructorId))
        {
            return Unauthorized();
        }

        var deleted = await _courseService.DeleteCourseAsync(
            id, instructorId);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}