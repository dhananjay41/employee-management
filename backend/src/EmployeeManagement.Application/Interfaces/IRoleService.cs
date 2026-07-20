using EmployeeManagement.Application.Common;
using EmployeeManagement.Application.DTOs.Role;

namespace EmployeeManagement.Application.Interfaces;

public interface IRoleService
{
    Task<RoleDto> GetByIdAsync(Guid id);
    Task<PaginatedResult<RoleDto>> GetPaginatedAsync(PaginationRequest request);
    Task<IEnumerable<RoleDto>> GetAllActiveAsync();
    Task<RoleDto> CreateAsync(CreateRoleDto dto, string? createdBy, string? ipAddress);
    Task<RoleDto> UpdateAsync(UpdateRoleDto dto, string? updatedBy, string? ipAddress);
    Task DeleteAsync(Guid id, string? deletedBy, string? ipAddress);
    Task<IEnumerable<PermissionDto>> GetAllPermissionsAsync();
}
