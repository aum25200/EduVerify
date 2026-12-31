
using EduVerify.Domain.Entities;
using EduVerify.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduVerify.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InstitutionsController : ControllerBase
{
    private readonly EduVerifyDbContext _context;

    public InstitutionsController(EduVerifyDbContext context)
    {
        _context = context;
    }

    // GET: api/institutions
    // Returns only active institutions
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Institution>>> GetInstitutions()
    {
        var institutions = await _context.Institutions
            .AsNoTracking()
            .Where(i => i.IsActive)
            .OrderBy(i => i.InstitutionName)
            .ToListAsync();

        return Ok(institutions);
    }

    // GET: api/institutions/5
    // Gets an institution by ID
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Institution>> GetInstitution(int id)
    {
        var institution = await _context.Institutions
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == id);

        if (institution == null)
        {
            return NotFound(new
            {
                message = "Institution not found."
            });
        }

        return Ok(institution);
    }

    // POST: api/institutions
    // Creates a new institution
    [HttpPost]
    public async Task<ActionResult<Institution>> CreateInstitution(
        Institution institution)
    {
        institution.Id = 0;
        institution.CreatedAt = DateTime.UtcNow;
        institution.IsActive = true;

        _context.Institutions.Add(institution);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetInstitution),
            new { id = institution.Id },
            institution);
    }

    // PUT: api/institutions/5
    // Updates an existing institution
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateInstitution(
        int id,
        Institution updatedInstitution)
    {
        var institution = await _context.Institutions.FindAsync(id);

        if (institution == null)
        {
            return NotFound(new
            {
                message = "Institution not found."
            });
        }

        institution.InstitutionName = updatedInstitution.InstitutionName;
        institution.InstitutionCode = updatedInstitution.InstitutionCode;
        institution.Email = updatedInstitution.Email;
        institution.Address = updatedInstitution.Address;
        institution.City = updatedInstitution.City;
        institution.State = updatedInstitution.State;
        institution.InstitutionType = updatedInstitution.InstitutionType;
        institution.ApprovedIntake = updatedInstitution.ApprovedIntake;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // PATCH: api/institutions/5/deactivate
    // Soft-deactivates an institution
    [HttpPatch("{id:int}/deactivate")]
    public async Task<IActionResult> DeactivateInstitution(int id)
    {
        var institution = await _context.Institutions.FindAsync(id);

        if (institution == null)
        {
            return NotFound(new
            {
                message = "Institution not found."
            });
        }

        institution.IsActive = false;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Institution deactivated successfully."
        });
    }
}
