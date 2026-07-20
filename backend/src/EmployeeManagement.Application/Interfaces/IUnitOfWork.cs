namespace EmployeeManagement.Application.Interfaces;

/// <summary>
/// Unit of Work interface to coordinate multiple repository operations in a single transaction.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IUserRepository Users { get; }
    IRoleRepository Roles { get; }
    IPermissionRepository Permissions { get; }
    IDepartmentRepository Departments { get; }
    IEmployeeRepository Employees { get; }
    IRefreshTokenRepository RefreshTokens { get; }
    IAuditLogRepository AuditLogs { get; }
    ISettingRepository Settings { get; }
    IEmployeeDocumentRepository EmployeeDocuments { get; }

    Task<int> SaveChangesAsync();
}
