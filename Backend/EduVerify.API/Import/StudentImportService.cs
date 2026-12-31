
using CsvHelper;
using EduVerify.Domain.Entities;
using EduVerify.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EduVerify.API.Import;

[CsvRecord]
public partial class StudentImportDto
{
    public string StudentCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int InstitutionId { get; set; }
}

public class StudentImportService
{
    private readonly EduVerifyDbContext _context;

    public StudentImportService(EduVerifyDbContext context)
    {
        _context = context;
    }

    public async Task<object> ImportStudentsAsync(Stream csvStream)
    {
        var successCount = 0;
        var errors = new List<string>();

        using var csv = CsvReader.Create(csvStream);

        var records = csv.GetRecords<StudentImportDto>().ToList();

        var rowNumber = 1;

        foreach (var record in records)
        {
            rowNumber++;

            if (string.IsNullOrWhiteSpace(record.StudentCode) ||
                string.IsNullOrWhiteSpace(record.FullName) ||
                string.IsNullOrWhiteSpace(record.Email))
            {
                errors.Add($"Row {rowNumber}: Required fields are missing.");
                continue;
            }

            if (record.InstitutionId <= 0 ||
                !await _context.Institutions.AnyAsync(
                    i => i.Id == record.InstitutionId))
            {
                errors.Add($"Student {record.StudentCode}: Invalid institution.");
                continue;
            }

            bool duplicate = await _context.Students.AnyAsync(s =>
                s.StudentCode == record.StudentCode ||
                s.Email == record.Email);

            if (duplicate)
            {
                errors.Add($"Student {record.StudentCode}: Already exists.");
                continue;
            }

            var student = new Student
            {
                StudentCode = record.StudentCode.Trim(),
                FullName = record.FullName.Trim(),
                Email = record.Email.Trim(),
                InstitutionId = record.InstitutionId,
                IsActive = true
            };

            _context.Students.Add(student);
            successCount++;
        }

        await _context.SaveChangesAsync();

        return new
        {
            message = "Student import completed.",
            totalImported = successCount,
            totalErrors = errors.Count,
            errors
        };
    }
}
