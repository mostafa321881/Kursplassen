using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Kursplassen.Api.Models;

namespace Kursplassen.Api.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Course> Courses { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Configure course location.
        builder.Entity<Course>()
            .Property(c => c.Location)
            .IsRequired()
            .HasMaxLength(200);

        // Configure UTC start date.
        builder.Entity<Course>()
            .Property(c => c.StartDate)
            .HasConversion(
                value => value,
                value => DateTime.SpecifyKind(
                    value, DateTimeKind.Utc));

        // Configure UTC end date.
        builder.Entity<Course>()
            .Property(c => c.EndDate)
            .HasConversion(
                value => value,
                value => DateTime.SpecifyKind(
                    value, DateTimeKind.Utc));

        // Configure course ownership.
        builder.Entity<Course>()
            .HasOne(c => c.Instructor)
            .WithMany()
            .HasForeignKey(c => c.InstructorId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}