
using EduVerify.Domain.Entities;
using EduVerify.Infrastructure.Data;
using EduVerify.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EduVerify.API.Controllers;

[ApiController]
[Route("api/consent-requests")]
[Authorize]
public class ConsentRequestsController : ControllerBase
{
    private readonly EduVerifyDbContext _context;
    private readonly AuditLogService _auditLogService;

    public ConsentRequestsController(
        EduVerifyDbContext context,
        AuditLogService auditLogService)
    {
        _context = context;
        _auditLogService = auditLogService;
    }

    // Recruiter creates a consent request
    [HttpPost]
    [Authorize(Roles = "Recruiter")]
    public async Task<IActionResult> CreateRequest(
        [FromBody] ConsentRequest request)
    {
        var recruiterId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(recruiterId))
            return Unauthorized();

        if (string.IsNullOrWhiteSpace(request.Purpose) ||
            request.Purpose.Length > 500)
        {
            return BadRequest(new
            {
                message = "Purpose is required and must not exceed 500 characters."
            });
        }

        var studentExists = await _context.Students
            .AnyAsync(s => s.Id == request.StudentId && s.IsActive);

        if (!studentExists)
        {
            return NotFound(new
            {
                message = "Active student not found."
            });
        }

        var consent = new ConsentRequest
        {
            StudentId = request.StudentId,
            RecruiterId = recruiterId,
            Purpose = request.Purpose,
            Status = "Pending",
            RequestedAt = DateTime.UtcNow
        };

        _context.ConsentRequests.Add(consent);
        await _context.SaveChangesAsync();

        await _auditLogService.LogAsync(
            "ConsentRequestCreated",
            "ConsentRequest",
            consent.Id.ToString(),
            $"Recruiter created a consent request for Student ID {consent.StudentId}."
        );

        return Ok(new
        {
            message = "Consent request created successfully.",
            consent
        });
    }

    // Student views their own consent requests
    [HttpGet("my-requests")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> GetMyRequests()
    {
        var identityUserId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(identityUserId))
            return Unauthorized();

        var requests = await _context.ConsentRequests
            .Where(c => c.Student != null &&
                        c.Student.IdentityUserId == identityUserId)
            .ToListAsync();

        return Ok(requests);
    }

    // Get a request only if the current user owns it
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetRequest(int id)
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var request = await _context.ConsentRequests
            .FirstOrDefaultAsync(c =>
                c.Id == id &&
                (
                    c.RecruiterId == userId ||
                    (User.IsInRole("Student") &&
                     c.Student != null &&
                     c.Student.IdentityUserId == userId)
                ));

        if (request == null)
            return NotFound();

        return Ok(request);
    }

    // Student approves or rejects a request
    [HttpPut("{id:int}/respond")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> Respond(
        int id,
        [FromBody] string status)
    {
        if (status != "Approved" && status != "Rejected")
        {
            return BadRequest(new
            {
                message = "Status must be Approved or Rejected."
            });
        }

        var identityUserId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(identityUserId))
            return Unauthorized();

        var request = await _context.ConsentRequests
            .FirstOrDefaultAsync(c =>
                c.Id == id &&
                c.Student != null &&
                c.Student.IdentityUserId == identityUserId);

        if (request == null)
            return NotFound();

        if (request.Status != "Pending")
        {
            return BadRequest(new
            {
                message = "This request has already been processed."
            });
        }

        request.Status = status;
        request.RespondedAt = DateTime.UtcNow;

        if (status == "Approved")
        {
            request.ExpiresAt = DateTime.UtcNow.AddDays(30);
        }

        await _context.SaveChangesAsync();

        await _auditLogService.LogAsync(
            status == "Approved"
                ? "ConsentApproved"
                : "ConsentRejected",
            "ConsentRequest",
            request.Id.ToString(),
            $"Student {status.ToLower()} consent request {request.Id}."
        );

        return Ok(new
        {
            message = $"Consent {status.ToLower()} successfully.",
            request
        });
    }
}
