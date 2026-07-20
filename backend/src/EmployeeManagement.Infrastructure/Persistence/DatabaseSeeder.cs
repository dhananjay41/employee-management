using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace EmployeeManagement.Infrastructure.Persistence;

/// <summary>
/// Seeds the database with initial roles, permissions, and admin user.
/// Called during application startup to ensure required data exists.
/// </summary>
public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var passwordService = scope.ServiceProvider.GetRequiredService<IPasswordService>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();

        try
        {
            await context.Database.MigrateAsync();
            logger.LogInformation("Database migrated successfully");

            if (!await context.Roles.AnyAsync())
            {
                await SeedRolesAndPermissions(context, logger);
            }

            if (!await context.Users.AnyAsync())
            {
                await SeedAdminUser(context, passwordService, logger);
            }

            if (!await context.Settings.AnyAsync())
            {
                await SeedSettings(context, logger);
            }

            if (!await context.Departments.AnyAsync())
            {
                await SeedDepartments(context, logger);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while seeding the database");
            throw;
        }
    }

    private static async Task SeedRolesAndPermissions(ApplicationDbContext context, ILogger logger)
    {
        // Create Permissions
        var permissions = new List<Permission>
        {
            // Dashboard
            new() { Id = Guid.NewGuid(), Name = "Dashboard.View", Module = "Dashboard", Description = "View dashboard" },

            // Employee
            new() { Id = Guid.NewGuid(), Name = "Employee.View", Module = "Employee", Description = "View employees" },
            new() { Id = Guid.NewGuid(), Name = "Employee.Create", Module = "Employee", Description = "Create employees" },
            new() { Id = Guid.NewGuid(), Name = "Employee.Edit", Module = "Employee", Description = "Edit employees" },
            new() { Id = Guid.NewGuid(), Name = "Employee.Delete", Module = "Employee", Description = "Delete employees" },
            new() { Id = Guid.NewGuid(), Name = "Employee.Export", Module = "Employee", Description = "Export employees" },

            // Department
            new() { Id = Guid.NewGuid(), Name = "Department.View", Module = "Department", Description = "View departments" },
            new() { Id = Guid.NewGuid(), Name = "Department.Create", Module = "Department", Description = "Create departments" },
            new() { Id = Guid.NewGuid(), Name = "Department.Edit", Module = "Department", Description = "Edit departments" },
            new() { Id = Guid.NewGuid(), Name = "Department.Delete", Module = "Department", Description = "Delete departments" },

            // User Management
            new() { Id = Guid.NewGuid(), Name = "User.View", Module = "User", Description = "View users" },
            new() { Id = Guid.NewGuid(), Name = "User.Create", Module = "User", Description = "Create users" },
            new() { Id = Guid.NewGuid(), Name = "User.Edit", Module = "User", Description = "Edit users" },
            new() { Id = Guid.NewGuid(), Name = "User.Delete", Module = "User", Description = "Delete users" },

            // Role Management
            new() { Id = Guid.NewGuid(), Name = "Role.View", Module = "Role", Description = "View roles" },
            new() { Id = Guid.NewGuid(), Name = "Role.Create", Module = "Role", Description = "Create roles" },
            new() { Id = Guid.NewGuid(), Name = "Role.Edit", Module = "Role", Description = "Edit roles" },
            new() { Id = Guid.NewGuid(), Name = "Role.Delete", Module = "Role", Description = "Delete roles" },

            // Settings
            new() { Id = Guid.NewGuid(), Name = "Settings.View", Module = "Settings", Description = "View settings" },
            new() { Id = Guid.NewGuid(), Name = "Settings.Edit", Module = "Settings", Description = "Edit settings" },

            // Audit Logs
            new() { Id = Guid.NewGuid(), Name = "AuditLog.View", Module = "AuditLog", Description = "View audit logs" },

            // Reports
            new() { Id = Guid.NewGuid(), Name = "Report.View", Module = "Report", Description = "View reports" },
            new() { Id = Guid.NewGuid(), Name = "Report.Export", Module = "Report", Description = "Export reports" },
        };

        await context.Permissions.AddRangeAsync(permissions);

        // Create Roles
        var adminRole = new Role
        {
            Id = Guid.NewGuid(),
            Name = "Admin",
            Description = "System Administrator with full access",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = "System"
        };

        var hrRole = new Role
        {
            Id = Guid.NewGuid(),
            Name = "HR",
            Description = "Human Resources with employee management access",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = "System"
        };

        var managerRole = new Role
        {
            Id = Guid.NewGuid(),
            Name = "Manager",
            Description = "Department Manager with limited access",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = "System"
        };

        var viewerRole = new Role
        {
            Id = Guid.NewGuid(),
            Name = "Viewer",
            Description = "Read-only access",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = "System"
        };

        await context.Roles.AddRangeAsync(adminRole, hrRole, managerRole, viewerRole);

        // Assign ALL permissions to Admin
        var adminPermissions = permissions.Select(p => new RolePermission
        {
            RoleId = adminRole.Id,
            PermissionId = p.Id
        });
        await context.RolePermissions.AddRangeAsync(adminPermissions);

        // HR: Dashboard, Employee (all), Department (view), Report (all)
        var hrPermissionNames = new[] { "Dashboard.View", "Employee.View", "Employee.Create", "Employee.Edit",
            "Employee.Delete", "Employee.Export", "Department.View", "Report.View", "Report.Export" };
        var hrPermissions = permissions
            .Where(p => hrPermissionNames.Contains(p.Name))
            .Select(p => new RolePermission { RoleId = hrRole.Id, PermissionId = p.Id });
        await context.RolePermissions.AddRangeAsync(hrPermissions);

        // Manager: Dashboard, Employee (view/edit), Department (view)
        var managerPermissionNames = new[] { "Dashboard.View", "Employee.View", "Employee.Edit", "Department.View" };
        var managerPermissions = permissions
            .Where(p => managerPermissionNames.Contains(p.Name))
            .Select(p => new RolePermission { RoleId = managerRole.Id, PermissionId = p.Id });
        await context.RolePermissions.AddRangeAsync(managerPermissions);

        // Viewer: Dashboard, Employee (view), Department (view)
        var viewerPermissionNames = new[] { "Dashboard.View", "Employee.View", "Department.View" };
        var viewerPermissions = permissions
            .Where(p => viewerPermissionNames.Contains(p.Name))
            .Select(p => new RolePermission { RoleId = viewerRole.Id, PermissionId = p.Id });
        await context.RolePermissions.AddRangeAsync(viewerPermissions);

        await context.SaveChangesAsync();
        logger.LogInformation("Seeded {Count} permissions and 4 roles", permissions.Count);
    }

    private static async Task SeedAdminUser(ApplicationDbContext context, IPasswordService passwordService, ILogger logger)
    {
        var adminRole = await context.Roles.FirstOrDefaultAsync(r => r.Name == "Admin");
        if (adminRole == null) return;

        var (hash, salt) = passwordService.HashPassword("Admin@123456");

        var admin = new User
        {
            Id = Guid.NewGuid(),
            Username = "admin",
            Email = "admin@employeemgmt.com",
            PasswordHash = hash,
            PasswordSalt = salt,
            RoleId = adminRole.Id,
            IsActive = true,
            MustChangePassword = true,
            PasswordChangedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = "System"
        };

        await context.Users.AddAsync(admin);
        await context.SaveChangesAsync();
        logger.LogInformation("Seeded admin user (admin / Admin@123456)");
    }

    private static async Task SeedSettings(ApplicationDbContext context, ILogger logger)
    {
        var settings = new List<Setting>
        {
            new() { Id = Guid.NewGuid(), Key = "App.Name", Value = "Employee Management System", Group = "General", Description = "Application name" },
            new() { Id = Guid.NewGuid(), Key = "App.Version", Value = "1.0.0", Group = "General", Description = "Application version" },
            new() { Id = Guid.NewGuid(), Key = "Auth.MaxFailedAttempts", Value = "5", Group = "Security", Description = "Max login attempts before lockout" },
            new() { Id = Guid.NewGuid(), Key = "Auth.LockoutMinutes", Value = "30", Group = "Security", Description = "Account lockout duration in minutes" },
            new() { Id = Guid.NewGuid(), Key = "Auth.PasswordExpiryDays", Value = "90", Group = "Security", Description = "Days before password expires" },
            new() { Id = Guid.NewGuid(), Key = "Auth.MinPasswordLength", Value = "8", Group = "Security", Description = "Minimum password length" },
            new() { Id = Guid.NewGuid(), Key = "Upload.MaxFileSize", Value = "5242880", Group = "Upload", Description = "Max upload file size in bytes (5MB)" },
            new() { Id = Guid.NewGuid(), Key = "Upload.AllowedExtensions", Value = ".jpg,.jpeg,.png,.pdf,.doc,.docx", Group = "Upload", Description = "Allowed file extensions" },
            new() { Id = Guid.NewGuid(), Key = "Pagination.DefaultPageSize", Value = "10", Group = "General", Description = "Default page size for lists" },
        };

        await context.Settings.AddRangeAsync(settings);
        await context.SaveChangesAsync();
        logger.LogInformation("Seeded {Count} application settings", settings.Count);
    }

    private static async Task SeedDepartments(ApplicationDbContext context, ILogger logger)
    {
        var departments = new List<Department>
        {
            new() { Id = Guid.NewGuid(), Name = "Engineering", Code = "ENG", Description = "Software Engineering Department", IsActive = true, CreatedAt = DateTime.UtcNow, CreatedBy = "System" },
            new() { Id = Guid.NewGuid(), Name = "Human Resources", Code = "HR", Description = "Human Resources Department", IsActive = true, CreatedAt = DateTime.UtcNow, CreatedBy = "System" },
            new() { Id = Guid.NewGuid(), Name = "Finance", Code = "FIN", Description = "Finance and Accounting Department", IsActive = true, CreatedAt = DateTime.UtcNow, CreatedBy = "System" },
            new() { Id = Guid.NewGuid(), Name = "Marketing", Code = "MKT", Description = "Marketing Department", IsActive = true, CreatedAt = DateTime.UtcNow, CreatedBy = "System" },
            new() { Id = Guid.NewGuid(), Name = "Sales", Code = "SAL", Description = "Sales Department", IsActive = true, CreatedAt = DateTime.UtcNow, CreatedBy = "System" },
        };

        await context.Departments.AddRangeAsync(departments);
        await context.SaveChangesAsync();
        logger.LogInformation("Seeded {Count} departments", departments.Count);
    }
}
