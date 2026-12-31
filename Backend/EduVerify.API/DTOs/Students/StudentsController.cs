
using EduVerify.API.DTOs.Students;
using EduVerify.Domain.Entities;
using EduVerify.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduVerify.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly EduVerifyDbContext _context;

    public StudentsController(EduVerifyDbContext context)
    {
        _context = context;
    }

    // GET: api/students
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Student>>> GetStudents()
    {
        var students = await _context.Students
            .AsNoTracking()
            .OrderBy(s => s.FullName)
            .ToListAsync();

        return Ok(students);
    }

    // GET: api/students/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Student>> GetStudent(int id)
    {
        var student = await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student == null)
        {
            return NotFound(new
            {
                message = "Student not found."
            });
        }

        return Ok(student);
    }

    // POST: api/students
    [HttpPost]
    public async Task<ActionResult<Student>> CreateStudent(
        CreateStudentRequest request)
    {
        // Check whether the institution exists and is active.
        var institutionExists = await _context.Institutions
            .AnyAsync(i =>
                i.Id == request.InstitutionId &&
                i.IsActive);

        if (!institutionExists)
        {
            return BadRequest(new
            {
                message = "Institution does not exist or is inactive."
            });
        }

        // Check duplicate Student Code.
        var studentCodeExists = await _context.Students
            .AnyAsync(s => s.StudentCode == request.StudentCode);

        if (studentCodeExists)
        {
            return Conflict(new
            {
                message = "Student Code already exists."
            });
        }

        // Check duplicate simulated APAAR ID.
        if (!string.IsNullOrWhiteSpace(request.ApaarId))
        {
            var apaarIdExists = await _context.Students
                .AnyAsync(s => s.ApaarId == request.ApaarId);

            if (apaarIdExists)
            {
                return Conflict(new
                {
                    message = "This APAAR ID is already registered."
                });
            }
        }

        var student = new Student
        {
            StudentCode = request.StudentCode.Trim(),
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim(),
            ApaarId = request.ApaarId?.Trim(),
            InstitutionId = request.InstitutionId,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        _context.Students.Add(student);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetStudent),
            new { id = student.Id },
            student);
    }

    // PUT: api/students/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateStudent(
        int id,
        UpdateStudentRequest request)
    {
        var student = await _context.Students.FindAsync(id);

        if (student == null)
        {
            return NotFound(new
            {
                message = "Student not found."
            });
        }

        if (!string.IsNullOrWhiteSpace(request.ApaarId))
        {
            var duplicateApaarId = await _context.Students
                .AnyAsync(s =>
                    s.ApaarId == request.ApaarId &&
                    s.Id != id);

            if (duplicateApaarId)
            {
                return Conflict(new
                {
                    message = "This APAAR ID is already registered."
                });
            }
        }

        student.FullName = request.FullName.Trim();
        student.Email = request.Email.Trim();
        student.ApaarId = request.ApaarId?.Trim();

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // PATCH: api/students/1/deactivate
    // Soft-deactivates a student without deleting academic history
    [HttpPatch("{id:int}/deactivate")]
    public async Task<IActionResult> DeactivateStudent(int id)
    {
        var student = await _context.Students.FindAsync(id);

        if (student == null)
        {
            return NotFound(new
            {
                message = "Student not found."
            });
        }

        student.IsActive = false;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Student deactivated successfully."
        });
    }

}
