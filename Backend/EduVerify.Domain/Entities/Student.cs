
namespace EduVerify.Domain.Entities;

public class Student
{
    public int Id { get; set; }

    public string StudentCode { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    // Demo identifier only; not official APAAR verification.
    public string? ApaarId { get; set; }

    public int InstitutionId { get; set; }

    public Institution? Institution { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;

    public string? IdentityUserId { get; set; }
}
