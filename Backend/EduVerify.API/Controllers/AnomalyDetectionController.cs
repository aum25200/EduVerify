
using EduVerify.API.Services;
using EduVerify.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduVerify.API.Controllers;

[ApiController]
[Route("api/anomalies")]
[Authorize(Roles = "CollegeAdmin,AICTEAdmin")]
public class AnomalyDetectionController : ControllerBase
{
    private readonly AnomalyDetectionService _detectionService;
    private readonly EduVerifyDbContext _context;

    public AnomalyDetectionController(
        AnomalyDetectionService detectionService,
        EduVerifyDbContext context)
    {
        _detectionService = detectionService;
        _context = context;
    }

    // Run anomaly detection
    [HttpPost("detect")]
    public async Task<IActionResult> DetectAnomalies()
    {
        var anomalies =
            await _detectionService.DetectAnomaliesAsync();

        return Ok(new
        {
            message = "Anomaly detection completed.",
            totalDetected = anomalies.Count,
            anomalies
        });
    }

    // View all detected anomalies
    [HttpGet]
    public async Task<IActionResult> GetAllAnomalies()
    {
        var anomalies = await _context.ValidationAnomalies
            .Include(a => a.Institution)
            .Include(a => a.Student)
            .OrderByDescending(a => a.DetectedAt)
            .ToListAsync();

        return Ok(new
        {
            totalRecords = anomalies.Count,
            anomalies
        });
    }

    // View anomalies for a particular student
    [HttpGet("student/{studentId:int}")]
    public async Task<IActionResult> GetStudentAnomalies(
        int studentId)
    {
        var anomalies = await _context.ValidationAnomalies
            .Where(a => a.StudentId == studentId)
            .OrderByDescending(a => a.DetectedAt)
            .ToListAsync();

        return Ok(new
        {
            studentId,
            totalRecords = anomalies.Count,
            anomalies
        });
    }

    // Resolve an anomaly
    [HttpPut("{id:int}/resolve")]
    public async Task<IActionResult> ResolveAnomaly(int id)
    {
        var anomaly = await _context.ValidationAnomalies
            .FirstOrDefaultAsync(a => a.Id == id);

        if (anomaly == null)
        {
            return NotFound(new
            {
                message = "Anomaly not found."
            });
        }

        if (anomaly.Status == "Resolved")
        {
            return BadRequest(new
            {
                message = "This anomaly is already resolved."
            });
        }

        anomaly.Status = "Resolved";
        anomaly.ResolvedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Anomaly resolved successfully.",
            anomaly
        });
    }
}
