using AutoMapper;
using EmployeeManagement.Application.Common;
using EmployeeManagement.Application.DTOs.AuditLog;
using EmployeeManagement.Application.Interfaces;

namespace EmployeeManagement.Application.Services;

public class AuditLogService : IAuditLogService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AuditLogService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PaginatedResult<AuditLogDto>> GetPaginatedAsync(PaginationRequest request, Guid? userId = null, string? entityName = null)
    {
        var result = await _unitOfWork.AuditLogs.GetPaginatedAsync(request, userId, entityName);

        return new PaginatedResult<AuditLogDto>
        {
            Items = _mapper.Map<List<AuditLogDto>>(result.Items),
            TotalCount = result.TotalCount,
            PageNumber = result.PageNumber,
            PageSize = result.PageSize
        };
    }
}
