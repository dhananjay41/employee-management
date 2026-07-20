using EmployeeManagement.Application.Common;
using EmployeeManagement.Application.DTOs.Department;

namespace EmployeeManagement.Application.Interfaces;

public interface IDepartmentService
{
    Task<DepartmentDto> GetByIdAsync(Guid id);
    Task<IEnumerable<DepartmentDto>> GetActiveDepartmentsAsync();
    Task<PaginatedResult<DepartmentDto>> GetPaginatedAsync(PaginationRequest request);
    Task<DepartmentDto> CreateAsync(CreateDepartmentDto dto, string? createdBy, string? ipAddress);
    Task<DepartmentDto> UpdateAsync(UpdateDepartmentDto dto, string? updatedBy, string? ipAddress);
    Task DeleteAsync(Guid id, string? deletedBy, string? ipAddress);
    Task<bool> ToggleStatusAsync(Guid id, string? updatedBy, string? ipAddress);
}
