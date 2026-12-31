
namespace EduVerify.Domain.Entities;

public class Institution
{
    public int Id { get; set; }

    public string InstitutionName { get; set; } = string.Empty;

    public string InstitutionCode { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string State { get; set; } = string.Empty;

    public string InstitutionType { get; set; } = string.Empty;

    public int ApprovedIntake { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;
}
