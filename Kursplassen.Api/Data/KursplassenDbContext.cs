using Kursplassen.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Kursplassen.Api.Data;

public class KursplassenDbContext : DbContext
{
    public KursplassenDbContext(DbContextOptions<KursplassenDbContext> options)
        : base(options)
    {
    }
    
    public DbSet<Course> Courses { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Registration> Registrations { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>(entity =>
        {
            entity.ToTable("courses");
            entity.HasKey(c => c.Id);
            entity.HasOne<User>()
                .WithMany()
                .HasForeignKey(c => c.OwnerUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(c => c.Id)
                .HasColumnName("id")
                .HasColumnType("char(36)")
                .IsRequired();

            entity.Property(c => c.OwnerUserId)
                .HasColumnName("owner_user_id")
                .HasColumnType("char(36)")
                .IsRequired();

            entity.Property(c => c.Title)
                .HasColumnName("title")
                .HasMaxLength(180)
                .IsRequired();

            entity.Property(c => c.Description)
                .HasColumnName("description")
                .HasColumnType("text")
                .IsRequired();

            entity.Property(c => c.StartsAtUtc)
                .HasColumnName("starts_at_utc")
                .HasColumnType("datetime(6)")
                .IsRequired();

            entity.Property(c => c.EndsAtUtc)
                .HasColumnName("ends_at_utc")
                .HasColumnType("datetime(6)")
                .IsRequired();

            entity.Property(c => c.Location)
                .HasColumnName("location")
                .HasMaxLength(180)
                .IsRequired();

            entity.Property(c => c.Capacity)
                .HasColumnName("capacity")
                .HasColumnType("int unsigned")
                .IsRequired();

            entity.Property(c => c.Status)
                .HasColumnName("status")
                .HasConversion<string>()
                .HasColumnType("enum('Draft', 'Published', 'Cancelled')")
                .IsRequired();

            entity.Property(c => c.CreatedAtUtc)
                .HasColumnName("created_at_utc")
                .HasColumnType("datetime(6)")
                .IsRequired();

            entity.Property(c => c.UpdatedAtUtc)
                .HasColumnName("updated_at_utc")
                .HasColumnType("datetime(6)")
                .IsRequired();
        });
            
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(u => u.Id);
            entity.HasIndex(u => u.Email).IsUnique();

            entity.Property(u => u.Id)
                .HasColumnName("id")
                .HasColumnType("char(36)")
                .IsRequired();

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

            entity.Property(u => u.Role)
                .HasColumnName("role")
                .HasConversion<string>()
                .HasColumnType("enum('Participant', 'Instructor')")
                .IsRequired();

            entity.Property(u => u.CreatedAtUtc)
                .HasColumnName("created_at_utc")
                .HasColumnType("datetime(6)")
                .IsRequired();

        });
        
        modelBuilder.Entity<Registration>(entity =>
        {
            entity.ToTable("registrations");
            entity.HasKey(r => r.Id);
            entity.HasOne<Course>() 
                .WithMany()
                .HasForeignKey(r => r.CourseId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<User>()
                .WithMany()
                .HasForeignKey(r => r.ParticipantUserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(r => new {r.CourseId, r.ActiveParticipantUserId})
                .IsUnique();

            entity.Property(r => r.Id)
                .HasColumnName("id")
                .HasColumnType("char(36)")
                .IsRequired();

            entity.Property(r => r.CourseId)
                .HasColumnName("course_id")
                .HasColumnType("char(36)")
                .IsRequired();

            entity.Property(r => r.ParticipantUserId)
                .HasColumnName("participant_user_id")
                .HasColumnType("char(36)")
                .IsRequired();

            entity.Property(r => r.RegisteredAtUtc)
                .HasColumnName("registered_at_utc")
                .HasColumnType("datetime(6)")
                .IsRequired();

            entity.Property(r => r.CancelledAtUtc)
                .HasColumnName("cancelled_at_utc")
                .HasColumnType("datetime(6)")
                .IsRequired(false);

            entity.Property(r => r.ActiveParticipantUserId)
                .HasColumnName("active_participant_user_id")
                .HasColumnType("char(36)")
                .IsRequired(false);
        });
    }
}