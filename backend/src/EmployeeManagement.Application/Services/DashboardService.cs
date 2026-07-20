using EmployeeManagement.Application.DTOs.Dashboard;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Enums;

namespace EmployeeManagement.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IUnitOfWork _unitOfWork;

    public DashboardService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<DashboardStatsDto> GetDashboardStatsAsync()
    {
        var totalEmployees = await _unitOfWork.Employees.CountAsync();
        var activeEmployees = await _unitOfWork.Employees.CountAsync(e => e.Status == EmployeeStatus.Active);
        var totalDepartments = await _unitOfWork.Departments.CountAsync();
        var recentActivityCount = await _unitOfWork.AuditLogs.CountAsync(a => a.Timestamp >= DateTime.UtcNow.AddDays(-7));
        
        var request = new EmployeeManagement.Application.Common.PaginationRequest { PageNumber = 1, PageSize = 5, SortBy = "createdAt", SortDescending = true };
        var recentEmployeesResult = await _unitOfWork.Employees.GetPaginatedAsync(request);
        var recentEmployees = recentEmployeesResult.Items
            .Select(e => new { e.Id, e.FullName, e.EmployeeCode, e.Designation, e.CreatedAt })
            .ToList();

        return new DashboardStatsDto
        {
            TotalEmployees = totalEmployees,
            ActiveEmployees = activeEmployees,
            TotalDepartments = totalDepartments,
            RecentActivityCount = recentActivityCount,
            RecentEmployees = recentEmployees
        };
    }
}
