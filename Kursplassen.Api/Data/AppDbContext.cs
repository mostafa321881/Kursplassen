using Microsoft.AspNetCore.Identity;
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

    public DbSet<Registration> Registrations { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Configure user table.
        builder.Entity<ApplicationUser>(entity =>
        {
            entity.ToTable("users");

            entity.Property(u => u.Id)
                .HasColumnName("id")
                .HasMaxLength(36)
                .HasColumnType("char(36)");

            entity.Property(u => u.Email)
                .HasColumnName("email")
                .HasMaxLength(254)
                .IsRequired();

            entity.Property(u => u.PasswordHash)
                .HasColumnName("password_hash")
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(u => u.DisplayName)
                .HasColumnName("display_name")
                .HasMaxLength(120)
                .IsRequired();

            entity.Property(u => u.CreatedAtUtc)
                .HasColumnName("created_at_utc")
                .HasColumnType("datetime(6)")
                .HasConversion(
                    value => value,
                    value => DateTime.SpecifyKind(
                        value, DateTimeKind.Utc));
        });

        // Align Identity user foreign keys.
        builder.Entity<IdentityUserRole<string>>()
            .Property(u => u.UserId)
            .HasMaxLength(36)
            .HasColumnType("char(36)");

        builder.Entity<IdentityUserClaim<string>>()
            .Property(u => u.UserId)
            .HasMaxLength(36)
            .HasColumnType("char(36)");

        builder.Entity<IdentityUserLogin<string>>()
            .Property(u => u.UserId)
            .HasMaxLength(36)
            .HasColumnType("char(36)");

        builder.Entity<IdentityUserToken<string>>()
            .Property(u => u.UserId)
            .HasMaxLength(36)
            .HasColumnType("char(36)");

        // Configure course table.
        builder.Entity<Course>(entity =>
        {
            entity.ToTable("courses");

            entity.HasKey(c => c.Id);

            entity.Property(c => c.Id)
                .HasColumnName("id")
                .HasConversion<string>()
                .HasMaxLength(36)
                .HasColumnType("char(36)")
                .ValueGeneratedNever();

            entity.Property(c => c.Title)
                .HasColumnName("title")
                .IsRequired()
                .HasMaxLength(180);

            entity.Property(c => c.Description)
                .HasColumnName("description")
                .HasColumnType("text")
                .IsRequired();

            entity.Property(c => c.StartDate)
                .HasColumnName("starts_at_utc")
                .HasColumnType("datetime(6)")
                .HasConversion(
                    value => value,
                    value => DateTime.SpecifyKind(
                        value, DateTimeKind.Utc));

            entity.Property(c => c.EndDate)
                .HasColumnName("ends_at_utc")
                .HasColumnType("datetime(6)")
                .HasConversion(
                    value => value,
                    value => DateTime.SpecifyKind(
                        value, DateTimeKind.Utc));

            entity.Property(c => c.Location)
                .HasColumnName("location")
                .IsRequired()
                .HasMaxLength(180);

            entity.Property(c => c.MaxParticipants)
                .HasColumnName("capacity")
                .HasConversion<uint>()
                .HasColumnType("int unsigned");

            entity.Property(c => c.Status)
                .HasColumnName("status")
                .HasConversion<string>()
                .HasColumnType(
                    "enum('Draft','Published','Cancelled')")
                .IsRequired();

            entity.Property(c => c.CreatedAtUtc)
                .HasColumnName("created_at_utc")
                .HasColumnType("datetime(6)")
                .HasConversion(
                    value => value,
                    value => DateTime.SpecifyKind(
                        value, DateTimeKind.Utc));

            entity.Property(c => c.UpdatedAtUtc)
                .HasColumnName("updated_at_utc")
                .HasColumnType("datetime(6)")
                .HasConversion(
                    value => value,
                    value => DateTime.SpecifyKind(
                        value, DateTimeKind.Utc));

            // Configure course ownership.
            entity.Property(c => c.InstructorId)
                .HasColumnName("owner_user_id")
                .HasMaxLength(36)
                .HasColumnType("char(36)")
                .IsRequired();

            entity.HasOne(c => c.Instructor)
                .WithMany()
                .HasForeignKey(c => c.InstructorId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure registration table.
        builder.Entity<Registration>(entity =>
        {
            entity.ToTable("registrations");

            entity.HasKey(r => r.Id);

            entity.Property(r => r.Id)
                .HasColumnName("id")
                .HasConversion<string>()
                .HasMaxLength(36)
                .HasColumnType("char(36)")
                .ValueGeneratedNever();

            entity.Property(r => r.CourseId)
                .HasColumnName("course_id")
                .HasConversion<string>()
                .HasMaxLength(36)
                .HasColumnType("char(36)")
                .IsRequired();

            entity.Property(r => r.ParticipantUserId)
                .HasColumnName("participant_user_id")
                .HasMaxLength(36)
                .HasColumnType("char(36)")
                .IsRequired();

            entity.Property(r => r.RegisteredAtUtc)
                .HasColumnName("registered_at_utc")
                .HasColumnType("datetime(6)")
                .HasConversion(
                    value => value,
                    value => DateTime.SpecifyKind(
                        value, DateTimeKind.Utc));

            entity.Property(r => r.CancelledAtUtc)
                .HasColumnName("cancelled_at_utc")
                .HasColumnType("datetime(6)")
                .HasConversion(
                    value => value,
                    value => value.HasValue
                        ? DateTime.SpecifyKind(
                            value.Value, DateTimeKind.Utc)
                        : (DateTime?)null)
                .IsRequired(false);

            // Generate the active participant ID automatically.
            entity.Property(r => r.ActiveParticipantUserId)
                .HasColumnName("active_participant_user_id")
                .HasMaxLength(36)
                .HasColumnType("char(36)")
                .HasComputedColumnSql(
                    "CASE WHEN `cancelled_at_utc` IS NULL " +
                    "THEN `participant_user_id` ELSE NULL END",
                    stored: true)
                .IsRequired(false);

            // Prevent duplicate active registrations.
            entity.HasIndex(r => new
                {
                    r.CourseId,
                    r.ActiveParticipantUserId
                })
                .IsUnique()
                .HasDatabaseName(
                    "UX_registrations_course_active_participant");

            // Configure course relationship.
            entity.HasOne(r => r.Course)
                .WithMany()
                .HasForeignKey(r => r.CourseId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            // Configure participant relationship.
            entity.HasOne(r => r.Participant)
                .WithMany()
                .HasForeignKey(r => r.ParticipantUserId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}