using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Infrastructure.Persistence;
using EmployeeManagement.Infrastructure.Repositories;

namespace EmployeeManagement.Infrastructure;

/// <summary>
/// Unit of Work implementation coordinating multiple repositories under a single transaction scope.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IUserRepository? _users;
    private IRoleRepository? _roles;
    private IPermissionRepository? _permissions;
    private IDepartmentRepository? _departments;
    private IEmployeeRepository? _employees;
    private IRefreshTokenRepository? _refreshTokens;
    private IAuditLogRepository? _auditLogs;
    private ISettingRepository? _settings;
    private IEmployeeDocumentRepository? _employeeDocuments;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public IUserRepository Users => _users ??= new UserRepository(_context);
    public IRoleRepository Roles => _roles ??= new RoleRepository(_context);
    public IPermissionRepository Permissions => _permissions ??= new PermissionRepository(_context);
    public IDepartmentRepository Departments => _departments ??= new DepartmentRepository(_context);
    public IEmployeeRepository Employees => _employees ??= new EmployeeRepository(_context);
    public IRefreshTokenRepository RefreshTokens => _refreshTokens ??= new RefreshTokenRepository(_context);
    public IAuditLogRepository AuditLogs => _auditLogs ??= new AuditLogRepository(_context);
    public ISettingRepository Settings => _settings ??= new SettingRepository(_context);
    public IEmployeeDocumentRepository EmployeeDocuments => _employeeDocuments ??= new EmployeeDocumentRepository(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
