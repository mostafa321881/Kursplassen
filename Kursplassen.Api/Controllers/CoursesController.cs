using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Kursplassen.Api.Data;
using Kursplassen.Api.DTOs;
using Kursplassen.Api.Models;

namespace Kursplassen.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly AppDbContext _context;

    public CoursesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/courses
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CourseDto>>> GetCourses()
    {
        var courses = await _context.Courses
            .AsNoTracking()
            .Select(c => new CourseDto
            {
                Id = c.Id,
                Title = c.Title,
                Description = c.Description,
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                MaxParticipants = c.MaxParticipants,
                Price = c.Price
            })
            .ToListAsync();

        return Ok(courses);
    }

    // GET: api/courses/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CourseDto>> GetCourse(int id)
    {
        var course = await _context.Courses
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course == null)
        {
            return NotFound();
        }

        var courseDto = new CourseDto
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description,
            StartDate = course.StartDate,
            EndDate = course.EndDate,
            MaxParticipants = course.MaxParticipants,
            Price = course.Price
        };

        return Ok(courseDto);
    }

    // POST: api/courses
    [HttpPost]
    public async Task<ActionResult<CourseDto>> CreateCourse(
        CreateCourseDto createCourseDto)
    {
        var course = new Course
        {
            Title = createCourseDto.Title,
            Description = createCourseDto.Description,
            StartDate = createCourseDto.StartDate!.Value,
            EndDate = createCourseDto.EndDate!.Value,
            MaxParticipants = createCourseDto.MaxParticipants,
            Price = createCourseDto.Price
        };

        _context.Courses.Add(course);

        await _context.SaveChangesAsync();

        var courseDto = new CourseDto
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description,
            StartDate = course.StartDate,
            EndDate = course.EndDate,
            MaxParticipants = course.MaxParticipants,
            Price = course.Price
        };

        return CreatedAtAction(
            nameof(GetCourse),
            new { id = course.Id },
            courseDto);
    }

    // PUT: api/courses/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateCourse(
        int id, UpdateCourseDto updateCourseDto)
    {
        var existingCourse = await _context.Courses
            .FirstOrDefaultAsync(c => c.Id == id);

        if (existingCourse == null)
        {
            return NotFound();
        }

        existingCourse.Title = updateCourseDto.Title;
        existingCourse.Description = updateCourseDto.Description;
        existingCourse.StartDate = updateCourseDto.StartDate!.Value;
        existingCourse.EndDate = updateCourseDto.EndDate!.Value;
        existingCourse.MaxParticipants = updateCourseDto.MaxParticipants;
        existingCourse.Price = updateCourseDto.Price;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/courses/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCourse(int id)
    {
        var course = await _context.Courses
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course == null)
        {
            return NotFound();
        }

        _context.Courses.Remove(course);

        await _context.SaveChangesAsync();

        return NoContent();
    }
}