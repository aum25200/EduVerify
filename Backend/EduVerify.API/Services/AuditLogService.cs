
using System.Security.Claims;
using EduVerify.Domain.Entities;
using EduVerify.Infrastructure.Data;

namespace EduVerify.API.Services;

public class AuditLogService
{
    private readonly EduVerifyDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuditLogService(
        EduVerifyDbContext context,
        IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task LogAsync(
        string action,
        string entityName,
        string? entityId = null,
        string? description = null)
    {
        var httpContext = _httpContextAccessor.HttpContext;

        var user = httpContext?.User;

        var userId =
            user?.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? user?.FindFirstValue("sub")
            ?? "Anonymous";

        var userRole = user?.Claims
            .Where(c => c.Type == ClaimTypes.Role || c.Type == "role")
            .Select(c => c.Value)
            .FirstOrDefault() ?? "Anonymous";

        var auditLog = new AuditLog
        {
            UserId = userId,
            UserRole = userRole,
            Action = action,
            EntityName = entityName,
            EntityId = entityId,
            Description = description,
            IpAddress = httpContext?.Connection.RemoteIpAddress?.ToString(),
            CreatedAt = DateTime.UtcNow
        };

        _context.AuditLogs.Add(auditLog);

        await _context.SaveChangesAsync();
    }
}
