using Microsoft.EntityFrameworkCore;
using Kursplassen.Api.Models;

namespace Kursplassen.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Course> Courses { get; set; }
}