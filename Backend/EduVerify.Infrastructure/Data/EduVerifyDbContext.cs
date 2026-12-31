
using EduVerify.Domain.Entities;
using EduVerify.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EduVerify.Infrastructure.Data;

public class EduVerifyDbContext : IdentityDbContext<ApplicationUser>
{
    public EduVerifyDbContext(
        DbContextOptions<EduVerifyDbContext> options)
        : base(options)
    {
    }

    public DbSet<Institution> Institutions { get; set; }
    public DbSet<Student> Students { get; set; }
    public DbSet<AcademicRecord> AcademicRecords { get; set; }
    public DbSet<Credential> Credentials { get; set; }
    public DbSet<ConsentRequest> ConsentRequests { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<ValidationAnomaly> ValidationAnomalies { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // INSTITUTION CONSTRAINTS
        modelBuilder.Entity<Institution>(entity =>
        {
            entity.Property(i => i.InstitutionName)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(i => i.InstitutionCode)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(i => i.InstitutionCode)
                .IsUnique();

            entity.Property(i => i.Email)
                .IsRequired()
                .HasMaxLength(150);
        });

        // STUDENT CONSTRAINTS
        modelBuilder.Entity<Student>(entity =>
        {
            entity.Property(s => s.StudentCode)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(s => s.StudentCode)
                .IsUnique();

            entity.Property(s => s.FullName)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(s => s.Email)
                .IsRequired()
                .HasMaxLength(150);

            // Connects Student record to ASP.NET Identity account
            entity.Property(s => s.IdentityUserId)
                .HasMaxLength(450);

            entity.HasIndex(s => s.IdentityUserId)
                .IsUnique()
                .HasFilter("[IdentityUserId] IS NOT NULL");

            entity.HasIndex(s => s.ApaarId)
                .IsUnique()
                .HasFilter("[ApaarId] IS NOT NULL");

            entity.HasOne(s => s.Institution)
                .WithMany()
                .HasForeignKey(s => s.InstitutionId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ACADEMIC RECORD CONSTRAINTS
        modelBuilder.Entity<AcademicRecord>(entity =>
        {
            entity.Property(a => a.CourseName)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(a => a.Semester)
                .IsRequired()
                .HasMaxLength(30);

            entity.Property(a => a.CGPA)
                .HasPrecision(4, 2);

            entity.ToTable(table =>
                table.HasCheckConstraint(
                    "CK_AcademicRecords_CGPA",
                    "[CGPA] >= 0 AND [CGPA] <= 10"));

            entity.HasOne(a => a.Student)
                .WithMany()
                .HasForeignKey(a => a.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // CREDENTIAL CONSTRAINTS
        modelBuilder.Entity<Credential>(entity =>
        {
            entity.Property(c => c.CredentialType)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(c => c.CredentialNumber)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasIndex(c => c.CredentialNumber)
                .IsUnique();

            entity.Property(c => c.DocumentHash)
                .IsRequired()
                .HasMaxLength(128);

            entity.HasOne(c => c.Student)
                .WithMany()
                .HasForeignKey(c => c.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // CONSENT REQUEST CONSTRAINTS
        modelBuilder.Entity<ConsentRequest>(entity =>
        {
            entity.Property(c => c.Purpose)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(c => c.Status)
                .IsRequired()
                .HasMaxLength(30);

            // Recruiter's ASP.NET Identity account ID
            entity.Property(c => c.RecruiterId)
                .IsRequired()
                .HasMaxLength(450);

            entity.HasOne(c => c.Student)
                .WithMany()
                .HasForeignKey(c => c.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // AUDIT LOG CONSTRAINTS
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.Property(a => a.UserId)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(a => a.Action)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(a => a.EntityName)
                .IsRequired()
                .HasMaxLength(100);
        });

        // VALIDATION ANOMALY CONSTRAINTS
        modelBuilder.Entity<ValidationAnomaly>(entity =>
        {
            entity.Property(a => a.AnomalyType)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(a => a.Description)
                .IsRequired()
                .HasMaxLength(1000);

            entity.Property(a => a.Severity)
                .IsRequired()
                .HasMaxLength(30);

            entity.Property(a => a.Status)
                .IsRequired()
                .HasMaxLength(30);

            entity.HasOne(a => a.Institution)
                .WithMany()
                .HasForeignKey(a => a.InstitutionId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.Student)
                .WithMany()
                .HasForeignKey(a => a.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
