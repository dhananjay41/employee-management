namespace EmployeeManagement.Application.Interfaces;

/// <summary>
/// Service interface for recording audit log entries.
/// </summary>
public interface IAuditService
{
    Task LogAsync(Guid? userId, string action, string entityName, string? entityId = null,
        object? oldValues = null, object? newValues = null, string? ipAddress = null);
}
