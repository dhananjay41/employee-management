using EmployeeManagement.Application.Common;
using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Application.Interfaces;

public interface IUserRepository : IGenericRepository<User>
{
    Task<User?> GetByUsernameAsync(string username);
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByIdWithRoleAsync(Guid id);
    Task<PaginatedResult<User>> GetPaginatedAsync(PaginationRequest request);
}

public interface IRoleRepository : IGenericRepository<Role>
{
    Task<Role?> GetByNameAsync(string name);
    Task<Role?> GetByIdWithPermissionsAsync(Guid id);
    Task<IEnumerable<Role>> GetActiveRolesAsync();
}

public interface IPermissionRepository : IGenericRepository<Permission>
{
    Task<IEnumerable<Permission>> GetByModuleAsync(string module);
    Task<IEnumerable<Permission>> GetByRoleIdAsync(Guid roleId);
    Task<IEnumerable<string>> GetPermissionNamesByRoleIdAsync(Guid roleId);
}

public interface IDepartmentRepository : IGenericRepository<Department>
{
    Task<Department?> GetByCodeAsync(string code);
    Task<Department?> GetByNameAsync(string name);
    Task<PaginatedResult<Department>> GetPaginatedAsync(PaginationRequest request);
    Task<IEnumerable<Department>> GetActiveDepartmentsAsync();
    Task<bool> HasEmployeesAsync(Guid departmentId);
}

public interface IEmployeeRepository : IGenericRepository<Employee>
{
    Task<Employee?> GetByCodeAsync(string employeeCode);
    Task<Employee?> GetByEmailAsync(string email);
    Task<Employee?> GetByIdWithDetailsAsync(Guid id);
    Task<PaginatedResult<Employee>> GetPaginatedAsync(PaginationRequest request, Guid? departmentId = null, string? status = null);
    Task<int> GetCountByDepartmentAsync(Guid departmentId);
    Task<int> GetCountByStatusAsync(string status);
    Task<IEnumerable<Employee>> GetByDepartmentAsync(Guid departmentId);
    Task<IEnumerable<Employee>> GetAllWithDetailsAsync();
    Task<bool> HasDirectReportsAsync(Guid employeeId);
}

public interface IRefreshTokenRepository : IGenericRepository<RefreshToken>
{
    Task<RefreshToken?> GetByTokenAsync(string token);
    Task<IEnumerable<RefreshToken>> GetActiveTokensByUserIdAsync(Guid userId);
    Task RevokeAllUserTokensAsync(Guid userId, string reason);
}

public interface IAuditLogRepository : IGenericRepository<AuditLog>
{
    Task<PaginatedResult<AuditLog>> GetPaginatedAsync(PaginationRequest request, Guid? userId = null, string? entityName = null);
}

public interface ISettingRepository : IGenericRepository<Setting>
{
    Task<Setting?> GetByKeyAsync(string key);
    Task<IEnumerable<Setting>> GetByGroupAsync(string group);
    Task<IEnumerable<string>> GetGroupsAsync();
}

public interface IEmployeeDocumentRepository : IGenericRepository<EmployeeDocument>
{
    Task<IEnumerable<EmployeeDocument>> GetByEmployeeIdAsync(Guid employeeId);
}
