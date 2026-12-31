
using System.ComponentModel.DataAnnotations;

namespace EduVerify.API.DTOs.AcademicRecords;

public class CreateAcademicRecordRequest
{
    [Required]
    public int StudentId { get; set; }

    [Required]
    [StringLength(100)]
    public string CourseName { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    public string Semester { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "10")]
    public decimal CGPA { get; set; }

    [Range(2000, 2100)]
    public int PassingYear { get; set; }
}
