namespace EmployeeManagement.Domain.Entities;

/// <summary>
/// Join table for the many-to-many relationship between Roles and Permissions.
/// Uses composite primary key (RoleId, PermissionId).
/// </summary>
public class RolePermission
{
    public Guid RoleId { get; set; }
    public Guid PermissionId { get; set; }

    // Navigation properties
    public virtual Role Role { get; set; } = null!;
    public virtual Permission Permission { get; set; } = null!;
}
