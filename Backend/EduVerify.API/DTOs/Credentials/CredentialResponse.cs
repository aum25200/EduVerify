
namespace EduVerify.API.DTOs.Credentials;

public class CredentialResponse
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public string CredentialType { get; set; } = string.Empty;
    public string CredentialNumber { get; set; } = string.Empty;
    public string DocumentHash { get; set; } = string.Empty;
    public DateTime IssuedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsVerified { get; set; }
    public bool IsRevoked { get; set; }
}
