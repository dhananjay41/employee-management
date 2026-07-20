using AutoMapper;
using EmployeeManagement.Application.Common;
using EmployeeManagement.Application.DTOs.Role;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Application.Services;

public class RoleService : IRoleService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IAuditService _auditService;

    public RoleService(IUnitOfWork unitOfWork, IMapper mapper, IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _auditService = auditService;
    }

    public async Task<RoleDto> GetByIdAsync(Guid id)
    {
        var role = await _unitOfWork.Roles.GetByIdWithPermissionsAsync(id);
        if (role == null)
            throw new KeyNotFoundException($"Role with ID {id} not found.");

        return _mapper.Map<RoleDto>(role);
    }

    public async Task<PaginatedResult<RoleDto>> GetPaginatedAsync(PaginationRequest request)
    {
        // For simplicity, we just fetch all and paginate in memory since roles are few.
        // In a real app, you'd add GetPaginatedAsync to IRoleRepository
        var allRoles = await _unitOfWork.Roles.GetAllAsync();
        var paged = allRoles
            .OrderBy(r => r.Name)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        return new PaginatedResult<RoleDto>
        {
            Items = _mapper.Map<List<RoleDto>>(paged),
            TotalCount = allRoles.Count(),
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }

    public async Task<IEnumerable<RoleDto>> GetAllActiveAsync()
    {
        var roles = await _unitOfWork.Roles.GetActiveRolesAsync();
        return _mapper.Map<IEnumerable<RoleDto>>(roles);
    }

    public async Task<RoleDto> CreateAsync(CreateRoleDto dto, string? createdBy, string? ipAddress)
    {
        var existing = await _unitOfWork.Roles.GetByNameAsync(dto.Name.Trim());
        if (existing != null)
            throw new ArgumentException($"Role '{dto.Name}' already exists.");

        var role = new Role
        {
            Name = dto.Name.Trim(),
            Description = dto.Description,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = createdBy
        };

        foreach (var pId in dto.PermissionIds)
        {
            role.RolePermissions.Add(new RolePermission { PermissionId = pId });
        }

        await _unitOfWork.Roles.AddAsync(role);
        await _unitOfWork.SaveChangesAsync();

        await _auditService.LogAsync(null, "Create", "Role", role.Id.ToString(), null, new { dto.Name }, ipAddress);
        return await GetByIdAsync(role.Id);
    }

    public async Task<RoleDto> UpdateAsync(UpdateRoleDto dto, string? updatedBy, string? ipAddress)
    {
        var role = await _unitOfWork.Roles.GetByIdWithPermissionsAsync(dto.Id);
        if (role == null)
            throw new KeyNotFoundException($"Role with ID {dto.Id} not found.");

        if (role.Name.Equals("Admin", StringComparison.OrdinalIgnoreCase) && !dto.IsActive)
            throw new InvalidOperationException("Cannot deactivate the Admin role.");

        var existing = await _unitOfWork.Roles.GetByNameAsync(dto.Name.Trim());
        if (existing != null && existing.Id != dto.Id)
            throw new ArgumentException($"Role '{dto.Name}' already exists.");

        var oldValues = new { role.Name, role.Description, role.IsActive };

        role.Name = dto.Name.Trim();
        role.Description = dto.Description;
        role.IsActive = dto.IsActive;
        role.UpdatedAt = DateTime.UtcNow;
        role.UpdatedBy = updatedBy;

        // Update permissions
        role.RolePermissions.Clear();
        foreach (var pId in dto.PermissionIds)
        {
            role.RolePermissions.Add(new RolePermission { PermissionId = pId });
        }

        _unitOfWork.Roles.Update(role);
        await _unitOfWork.SaveChangesAsync();

        await _auditService.LogAsync(null, "Update", "Role", role.Id.ToString(), oldValues, new { dto.Name, dto.IsActive }, ipAddress);
        return await GetByIdAsync(role.Id);
    }

    public async Task DeleteAsync(Guid id, string? deletedBy, string? ipAddress)
    {
        var role = await _unitOfWork.Roles.GetByIdAsync(id);
        if (role == null)
            throw new KeyNotFoundException($"Role with ID {id} not found.");

        if (role.Name.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Cannot delete the Admin role.");

        _unitOfWork.Roles.Remove(role);
        await _unitOfWork.SaveChangesAsync();

        await _auditService.LogAsync(null, "Delete", "Role", id.ToString(), new { role.Name }, null, ipAddress);
    }

    public async Task<IEnumerable<PermissionDto>> GetAllPermissionsAsync()
    {
        var perms = await _unitOfWork.Permissions.GetAllAsync();
        return _mapper.Map<IEnumerable<PermissionDto>>(perms.OrderBy(p => p.Module).ThenBy(p => p.Name));
    }
}
