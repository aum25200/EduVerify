
namespace EduVerify.Domain.Entities;

public class Credential
{
    public int Id { get; set; }

    public int StudentId { get; set; }

    public Student? Student { get; set; }

    public string CredentialType { get; set; } = string.Empty;

    public string CredentialNumber { get; set; } = string.Empty;

    public string FilePath { get; set; } = string.Empty;

    public string DocumentHash { get; set; } = string.Empty;

    public DateTime IssuedAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsVerified { get; set; } = false;

    public bool IsRevoked { get; set; } = false;
}
