using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Kursplassen.Api.Data;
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
    public async Task<ActionResult<IEnumerable<Course>>> GetCourses()
    {
        var courses = await _context.Courses
            .AsNoTracking()
            .ToListAsync();

        return Ok(courses);
    }
}