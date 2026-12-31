
using EduVerify.API.DTOs.AcademicRecords;
using EduVerify.Domain.Entities;
using EduVerify.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduVerify.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AcademicRecordsController : ControllerBase
{
    private readonly EduVerifyDbContext _context;

    public AcademicRecordsController(EduVerifyDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AcademicRecord>>> GetAllRecords()
    {
        var records = await _context.AcademicRecords
            .AsNoTracking()
            .OrderByDescending(a => a.PassingYear)
            .ToListAsync();

        return Ok(records);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AcademicRecord>> GetRecord(int id)
    {
        var record = await _context.AcademicRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id);

        if (record == null)
        {
            return NotFound(new
            {
                message = "Academic record not found."
            });
        }

        return Ok(record);
    }

    [HttpGet("student/{studentId:int}")]
    public async Task<ActionResult<IEnumerable<AcademicRecord>>> GetStudentRecords(
        int studentId)
    {
        var studentExists = await _context.Students
            .AnyAsync(s => s.Id == studentId);

        if (!studentExists)
        {
            return NotFound(new
            {
                message = "Student not found."
            });
        }

        var records = await _context.AcademicRecords
            .AsNoTracking()
            .Where(a => a.StudentId == studentId)
            .OrderBy(a => a.PassingYear)
            .ToListAsync();

        return Ok(records);
    }

    [HttpPost]
    public async Task<ActionResult<AcademicRecord>> CreateRecord(
        CreateAcademicRecordRequest request)
    {
        var student = await _context.Students
            .FirstOrDefaultAsync(s =>
                s.Id == request.StudentId && s.IsActive);

        if (student == null)
        {
            return BadRequest(new
            {
                message = "Student does not exist or is inactive."
            });
        }

        var record = new AcademicRecord
        {
            StudentId = request.StudentId,
            CourseName = request.CourseName.Trim(),
            Semester = request.Semester.Trim(),
            CGPA = request.CGPA,
            PassingYear = request.PassingYear,
            CreatedAt = DateTime.UtcNow,
            IsVerified = false
        };

        _context.AcademicRecords.Add(record);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetRecord),
            new { id = record.Id },
            record);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateRecord(
        int id,
        UpdateAcademicRecordRequest request)
    {
        var record = await _context.AcademicRecords.FindAsync(id);

        if (record == null)
        {
            return NotFound(new
            {
                message = "Academic record not found."
            });
        }

        if (record.IsVerified)
        {
            return Conflict(new
            {
                message = "Verified academic records cannot be edited."
            });
        }

        record.CourseName = request.CourseName.Trim();
        record.Semester = request.Semester.Trim();
        record.CGPA = request.CGPA;
        record.PassingYear = request.PassingYear;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPatch("{id:int}/verify")]
    public async Task<IActionResult> VerifyRecord(int id)
    {
        var record = await _context.AcademicRecords.FindAsync(id);

        if (record == null)
        {
            return NotFound(new
            {
                message = "Academic record not found."
            });
        }

        if (record.IsVerified)
        {
            return Conflict(new
            {
                message = "Academic record is already verified."
            });
        }

        record.IsVerified = true;
        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Academic record verified successfully."
        });
    }
}
