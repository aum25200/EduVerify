
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace EduVerify.API.DTOs.Credentials;

public class CreateCredentialRequest
{
    [Required]
    public int StudentId { get; set; }

    [Required]
    [StringLength(50)]
    public string CredentialType { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string CredentialNumber { get; set; } = string.Empty;

    [Required]
    public DateTime IssuedAt { get; set; }

    [Required]
    public IFormFile File { get; set; } = null!;
}
