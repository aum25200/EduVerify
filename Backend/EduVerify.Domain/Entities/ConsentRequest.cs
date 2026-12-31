
namespace EduVerify.Domain.Entities;

public class ConsentRequest
{
    public int Id { get; set; }

    // Student's record ID from the Students table
    public int StudentId { get; set; }

    public Student? Student { get; set; }

    // Recruiter's ASP.NET Identity GUID
    public string RecruiterId { get; set; } = string.Empty;

    public string Purpose { get; set; } = string.Empty;

    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;

    public DateTime? RespondedAt { get; set; }

    public DateTime? ExpiresAt { get; set; }

    // Pending, Approved, or Rejected
    public string Status { get; set; } = "Pending";
}
