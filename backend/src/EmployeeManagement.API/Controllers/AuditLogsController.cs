using EmployeeManagement.Application.Common;
using EmployeeManagement.Application.DTOs.AuditLog;
using EmployeeManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers;

[ApiController]
[Route("api/v1/audit-logs")]
[Authorize(Policy = "AuditLog.View")]
public class AuditLogsController : ControllerBase
{
    private readonly IAuditLogService _auditLogService;

    public AuditLogsController(IAuditLogService auditLogService)
    {
        _auditLogService = auditLogService;
    }

    [HttpGet]
    public async Task<IActionResult> GetPaginated(
        [FromQuery] PaginationRequest request,
        [FromQuery] Guid? userId,
        [FromQuery] string? entityName)
    {
        // Enforce default sorting if not provided
        if (string.IsNullOrEmpty(request.SortBy))
        {
            request.SortBy = "timestamp";
            request.SortDescending = true;
        }

        var result = await _auditLogService.GetPaginatedAsync(request, userId, entityName);
        return Ok(ApiResponse<PaginatedResult<AuditLogDto>>.SuccessResponse(result));
    }
}
