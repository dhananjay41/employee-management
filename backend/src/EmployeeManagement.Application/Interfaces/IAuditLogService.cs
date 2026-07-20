using EmployeeManagement.Application.Common;
using EmployeeManagement.Application.DTOs.AuditLog;

namespace EmployeeManagement.Application.Interfaces;

public interface IAuditLogService
{
    Task<PaginatedResult<AuditLogDto>> GetPaginatedAsync(PaginationRequest request, Guid? userId = null, string? entityName = null);
}
