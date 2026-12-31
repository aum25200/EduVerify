
namespace EduVerify.Domain.Entities;

public class AcademicRecord
{
    public int Id { get; set; }

    public int StudentId { get; set; }

    public Student? Student { get; set; }

    public string CourseName { get; set; } = string.Empty;

    public string Semester { get; set; } = string.Empty;

    public decimal CGPA { get; set; }

    public int PassingYear { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsVerified { get; set; } = false;
}
