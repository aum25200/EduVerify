
using EduVerify.Domain.Entities;
using EduVerify.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EduVerify.API.Services;

public class AnomalyDetectionService
{
    private readonly EduVerifyDbContext _context;

    public AnomalyDetectionService(EduVerifyDbContext context)
    {
        _context = context;
    }

    public async Task<List<ValidationAnomaly>> DetectAnomaliesAsync()
    {
        var anomalies = new List<ValidationAnomaly>();

        var records = await _context.AcademicRecords
            .Include(a => a.Student)
            .ToListAsync();

        foreach (var record in records)
        {
            if (record.Student == null)
                continue;

            // Rule 1: Invalid CGPA
            if (record.CGPA < 0 || record.CGPA > 10)
            {
                await AddIfNotExistsAsync(
                    anomalies,
                    record,
                    "InvalidCGPA",
                    $"Academic record {record.Id} contains invalid CGPA: {record.CGPA}.",
                    "High");
            }

            // Rule 2: Missing course name
            if (string.IsNullOrWhiteSpace(record.CourseName))
            {
                await AddIfNotExistsAsync(
                    anomalies,
                    record,
                    "MissingCourseName",
                    $"Academic record {record.Id} has no course name.",
                    "Medium");
            }

            // Rule 3: Missing semester
            if (string.IsNullOrWhiteSpace(record.Semester))
            {
                await AddIfNotExistsAsync(
                    anomalies,
                    record,
                    "MissingSemester",
                    $"Academic record {record.Id} has no semester information.",
                    "Medium");
            }

            // Rule 4: Invalid passing year
            int currentYear = DateTime.UtcNow.Year;

            if (record.PassingYear < 1950 ||
                record.PassingYear > currentYear)
            {
                await AddIfNotExistsAsync(
                    anomalies,
                    record,
                    "InvalidPassingYear",
                    $"Academic record {record.Id} has an unusual passing year: {record.PassingYear}.",
                    "High");
            }

            // Rule 5: Unusually high CGPA
            if (record.CGPA == 10)
            {
                await AddIfNotExistsAsync(
                    anomalies,
                    record,
                    "UnusuallyHighCGPA",
                    $"Academic record {record.Id} has a CGPA of 10.0 and requires manual review.",
                    "Low");
            }
        }

        if (anomalies.Count > 0)
        {
            _context.ValidationAnomalies.AddRange(anomalies);
            await _context.SaveChangesAsync();
        }

        return anomalies;
    }

    private async Task AddIfNotExistsAsync(
        List<ValidationAnomaly> anomalies,
        AcademicRecord record,
        string anomalyType,
        string description,
        string severity)
    {
        bool alreadyExists = await _context.ValidationAnomalies
            .AnyAsync(a =>
                a.StudentId == record.StudentId &&
                a.AnomalyType == anomalyType &&
                a.Description == description &&
                a.Status == "Open");

        if (alreadyExists)
            return;

        anomalies.Add(new ValidationAnomaly
        {
            InstitutionId = record.Student!.InstitutionId,
            StudentId = record.StudentId,
            AnomalyType = anomalyType,
            Description = description,
            Severity = severity,
            Status = "Open",
            DetectedAt = DateTime.UtcNow
        });
    }
}
