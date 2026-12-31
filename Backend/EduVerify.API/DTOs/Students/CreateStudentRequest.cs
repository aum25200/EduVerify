
using System.ComponentModel.DataAnnotations;

namespace EduVerify.API.DTOs.Students;

public class CreateStudentRequest
{
    [Required]
    [StringLength(30)]
    public string StudentCode { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    // Optional simulated APAAR identifier.
    // This validates format, not official identity.
    [RegularExpression(@"^\d{12}$",
        ErrorMessage = "APAAR ID must contain exactly 12 digits.")]
    public string? ApaarId { get; set; }

    [Range(1, int.MaxValue)]
    public int InstitutionId { get; set; }
}
