
using System.ComponentModel.DataAnnotations;

namespace EduVerify.API.DTOs.Students;

public class UpdateStudentRequest
{
    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [RegularExpression(@"^\d{12}$",
        ErrorMessage = "APAAR ID must contain exactly 12 digits.")]
    public string? ApaarId { get; set; }
}
