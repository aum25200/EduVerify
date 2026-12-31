
using System.Security.Cryptography;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

using EduVerify.API.DTOs.Credentials;
using EduVerify.API.Services;
using EduVerify.Domain.Entities;
using EduVerify.Infrastructure.Data;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

using QRCoder;

namespace EduVerify.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CredentialsController : ControllerBase
{
    private readonly EduVerifyDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private readonly AuditLogService _auditLogService;

    public CredentialsController(
        EduVerifyDbContext context,
        IWebHostEnvironment environment,
        AuditLogService auditLogService)
    {
        _context = context;
        _environment = environment;
        _auditLogService = auditLogService;
    }

    private string? GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
    }

    // Checks whether the current user can access a student's credentials.
    private async Task<bool> CanAccessStudentCredentials(int studentId)
    {
        var userId = GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return false;

        // College administrators can access all student credentials.
        if (User.IsInRole("CollegeAdmin") ||
            User.IsInRole("AICTEAdmin"))
        {
            return true;
        }

        // Students can access only their own credentials.
        if (User.IsInRole("Student"))
        {
            return await _context.Students.AnyAsync(s =>
                s.Id == studentId &&
                s.IdentityUserId == userId &&
                s.IsActive);
        }

        // Recruiters must have the latest approved and unexpired consent.
        if (User.IsInRole("Recruiter"))
        {
            var latestConsent = await _context.ConsentRequests
                .AsNoTracking()
                .Where(c =>
                    c.StudentId == studentId &&
                    c.RecruiterId == userId)
                .OrderByDescending(c => c.RequestedAt)
                .ThenByDescending(c => c.Id)
                .FirstOrDefaultAsync();

            if (latestConsent == null)
                return false;

            return latestConsent.Status == "Approved" &&
                   latestConsent.ExpiresAt.HasValue &&
                   latestConsent.ExpiresAt.Value > DateTime.UtcNow;
        }

        return false;
    }

    // POST: api/credentials
    [HttpPost]
    [Authorize(Roles = "CollegeAdmin,AICTEAdmin")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    public async Task<ActionResult<CredentialResponse>> CreateCredential(
        [FromForm] CreateCredentialRequest request)
    {
        var studentExists = await _context.Students
            .AnyAsync(s => s.Id == request.StudentId && s.IsActive);

        if (!studentExists)
            return BadRequest(new { message = "Student does not exist or is inactive." });

        var credentialExists = await _context.Credentials
            .AnyAsync(c => c.CredentialNumber == request.CredentialNumber);

        if (credentialExists)
            return Conflict(new { message = "Credential number already exists." });

        if (request.File == null || request.File.Length == 0)
            return BadRequest(new { message = "Please upload a PDF file." });

        if (request.File.Length > 5 * 1024 * 1024)
            return BadRequest(new { message = "File size cannot exceed 5 MB." });

        if (!string.Equals(
            Path.GetExtension(request.File.FileName),
            ".pdf",
            StringComparison.OrdinalIgnoreCase))
            return BadRequest(new { message = "Only PDF files are allowed." });

        await using var inputStream = request.File.OpenReadStream();

        byte[] header = new byte[5];
        int bytesRead = await inputStream.ReadAsync(header);

        if (bytesRead != 5 ||
            System.Text.Encoding.ASCII.GetString(header) != "%PDF-")
            return BadRequest(new { message = "The uploaded file is not a valid PDF." });

        inputStream.Position = 0;

        byte[] hashBytes = await SHA256.HashDataAsync(inputStream);
        string documentHash = Convert.ToHexString(hashBytes);

        inputStream.Position = 0;

        string folderPath = Path.Combine(
            _environment.ContentRootPath,
            "wwwroot",
            "credentials");

        Directory.CreateDirectory(folderPath);

        string fileName = $"{Guid.NewGuid():N}.pdf";
        string fullPath = Path.Combine(folderPath, fileName);

        await using (var fileStream = new FileStream(
            fullPath,
            FileMode.CreateNew))
        {
            await inputStream.CopyToAsync(fileStream);
        }

        var credential = new Credential
        {
            StudentId = request.StudentId,
            CredentialType = request.CredentialType.Trim(),
            CredentialNumber = request.CredentialNumber.Trim(),
            FilePath = $"/credentials/{fileName}",
            DocumentHash = documentHash,
            IssuedAt = request.IssuedAt,
            CreatedAt = DateTime.UtcNow,
            IsVerified = false,
            IsRevoked = false
        };

        _context.Credentials.Add(credential);
        await _context.SaveChangesAsync();

        await _auditLogService.LogAsync(
            "CredentialCreated",
            "Credential",
            credential.Id.ToString(),
            $"Credential {credential.CredentialNumber} created for Student ID {credential.StudentId}.");

        var response = new CredentialResponse
        {
            Id = credential.Id,
            StudentId = credential.StudentId,
            CredentialType = credential.CredentialType,
            CredentialNumber = credential.CredentialNumber,
            DocumentHash = credential.DocumentHash,
            IssuedAt = credential.IssuedAt,
            CreatedAt = credential.CreatedAt,
            IsVerified = credential.IsVerified,
            IsRevoked = credential.IsRevoked
        };

        return CreatedAtAction(
            nameof(GetCredential),
            new { id = credential.Id },
            response);
    }

    // GET: api/credentials/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CredentialResponse>> GetCredential(int id)
    {
        var credential = await _context.Credentials
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (credential == null)
            return NotFound(new { message = "Credential not found." });

        bool allowed = await CanAccessStudentCredentials(credential.StudentId);

        if (!allowed)
            return Forbid();

        return Ok(new CredentialResponse
        {
            Id = credential.Id,
            StudentId = credential.StudentId,
            CredentialType = credential.CredentialType,
            CredentialNumber = credential.CredentialNumber,
            DocumentHash = credential.DocumentHash,
            IssuedAt = credential.IssuedAt,
            CreatedAt = credential.CreatedAt,
            IsVerified = credential.IsVerified,
            IsRevoked = credential.IsRevoked
        });
    }

    // GET: api/credentials/student/{studentId}
    [HttpGet("student/{studentId:int}")]
    public async Task<ActionResult<IEnumerable<CredentialResponse>>>
        GetStudentCredentials(int studentId)
    {
        var studentExists = await _context.Students
            .AnyAsync(s => s.Id == studentId);

        if (!studentExists)
            return NotFound(new { message = "Student not found." });

        bool allowed = await CanAccessStudentCredentials(studentId);

        if (!allowed)
            return Forbid();

        var credentials = await _context.Credentials
            .AsNoTracking()
            .Where(c => c.StudentId == studentId)
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new CredentialResponse
            {
                Id = c.Id,
                StudentId = c.StudentId,
                CredentialType = c.CredentialType,
                CredentialNumber = c.CredentialNumber,
                DocumentHash = c.DocumentHash,
                IssuedAt = c.IssuedAt,
                CreatedAt = c.CreatedAt,
                IsVerified = c.IsVerified,
                IsRevoked = c.IsRevoked
            })
            .ToListAsync();

        return Ok(credentials);
    }

    // GET: api/credentials/verify/{credentialNumber}
    [AllowAnonymous]
    [HttpGet("verify/{credentialNumber}")]
    public async Task<IActionResult> VerifyCredential(string credentialNumber)
    {
        var credential = await _context.Credentials
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CredentialNumber == credentialNumber);

        if (credential == null)
            return NotFound(new
            {
                message = "Credential not found.",
                isVerified = false
            });

        if (credential.IsRevoked)
            return Ok(new
            {
                message = "This credential has been revoked.",
                isVerified = false,
                isRevoked = true
            });

        return Ok(new
        {
            message = credential.IsVerified
                ? "Credential is verified."
                : "Credential is registered but verification is pending.",
            credential.CredentialNumber,
            credential.CredentialType,
            credential.StudentId,
            credential.DocumentHash,
            credential.IsVerified,
            credential.IsRevoked
        });
    }

    // PATCH: api/credentials/{id}/verify
    [HttpPatch("{id:int}/verify")]
    [Authorize(Roles = "CollegeAdmin,AICTEAdmin")]
    public async Task<IActionResult> MarkCredentialVerified(int id)
    {
        var credential = await _context.Credentials
            .FirstOrDefaultAsync(c => c.Id == id);

        if (credential == null)
            return NotFound(new { message = "Credential not found." });

        if (credential.IsRevoked)
            return Conflict(new { message = "A revoked credential cannot be verified." });

        if (credential.IsVerified)
            return Conflict(new { message = "Credential is already verified." });

        credential.IsVerified = true;
        await _context.SaveChangesAsync();

        await _auditLogService.LogAsync(
            "CredentialVerified",
            "Credential",
            credential.Id.ToString(),
            $"Credential {credential.CredentialNumber} verified.");

        return Ok(new
        {
            message = "Credential marked as verified successfully.",
            credential.Id,
            credential.CredentialNumber,
            credential.IsVerified
        });
    }

    // PATCH: api/credentials/{id}/revoke
    [HttpPatch("{id:int}/revoke")]
    [Authorize(Roles = "CollegeAdmin,AICTEAdmin")]
    public async Task<IActionResult> RevokeCredential(int id)
    {
        var credential = await _context.Credentials
            .FirstOrDefaultAsync(c => c.Id == id);

        if (credential == null)
            return NotFound(new { message = "Credential not found." });

        if (credential.IsRevoked)
            return Conflict(new { message = "Credential is already revoked." });

        credential.IsRevoked = true;
        await _context.SaveChangesAsync();

        await _auditLogService.LogAsync(
            "CredentialRevoked",
            "Credential",
            credential.Id.ToString(),
            $"Credential {credential.CredentialNumber} revoked.");

        return Ok(new
        {
            message = "Credential revoked successfully.",
            credential.Id,
            credential.CredentialNumber,
            credential.IsRevoked
        });
    }

    // GET: api/credentials/{id}/qrcode
    [HttpGet("{id:int}/qrcode")]
    public async Task<IActionResult> GenerateCredentialQrCode(int id)
    {
        var credential = await _context.Credentials
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (credential == null)
            return NotFound(new { message = "Credential not found." });

        bool allowed = await CanAccessStudentCredentials(credential.StudentId);

        if (!allowed)
            return Forbid();

        string verificationUrl =
            $"{Request.Scheme}://{Request.Host}" +
            $"{Request.PathBase}/api/credentials/verify/" +
            Uri.EscapeDataString(credential.CredentialNumber);

        using var qrGenerator = new QRCodeGenerator();

        using var qrCodeData = qrGenerator.CreateQrCode(
            verificationUrl,
            QRCodeGenerator.ECCLevel.Q);

        var qrCode = new PngByteQRCode(qrCodeData);
        byte[] qrCodeBytes = qrCode.GetGraphic(20);

        return File(
            qrCodeBytes,
            "image/png",
            $"Credential-{credential.CredentialNumber}.png");
    }
}
