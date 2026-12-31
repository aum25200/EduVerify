
using EduVerify.API.Import;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduVerify.API.Controllers;

[ApiController]
[Route("api/import")]
[Authorize(Roles = "CollegeAdmin,AICTEAdmin")]
public class StudentImportController : ControllerBase
{
    private readonly StudentImportService _importService;

    public StudentImportController(StudentImportService importService)
    {
        _importService = importService;
    }

    [HttpPost("students")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> ImportStudents(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new
            {
                message = "Please upload a CSV file."
            });
        }

        if (!Path.GetExtension(file.FileName)
            .Equals(".csv", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new
            {
                message = "Only CSV files are allowed."
            });
        }

        if (file.Length > 5 * 1024 * 1024)
        {
            return BadRequest(new
            {
                message = "File size cannot exceed 5 MB."
            });
        }

        using var stream = file.OpenReadStream();

        var result = await _importService.ImportStudentsAsync(stream);

        return Ok(result);
    }
}
