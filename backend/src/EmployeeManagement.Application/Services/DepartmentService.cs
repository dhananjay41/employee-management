using AutoMapper;
using EmployeeManagement.Application.Common;
using EmployeeManagement.Application.DTOs.Department;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EmployeeManagement.Application.Services;

public class DepartmentService : IDepartmentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IAuditService _auditService;
    private readonly ILogger<DepartmentService> _logger;

    public DepartmentService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IAuditService auditService,
        ILogger<DepartmentService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _auditService = auditService;
        _logger = logger;
    }

    public async Task<DepartmentDto> GetByIdAsync(Guid id)
    {
        var department = await _unitOfWork.Departments.GetByIdAsync(id);
        if (department == null)
            throw new KeyNotFoundException($"Department with ID {id} not found.");

        var dto = _mapper.Map<DepartmentDto>(department);
        dto.EmployeeCount = await _unitOfWork.Employees.GetCountByDepartmentAsync(id);
        return dto;
    }

    public async Task<IEnumerable<DepartmentDto>> GetActiveDepartmentsAsync()
    {
        var departments = await _unitOfWork.Departments.GetActiveDepartmentsAsync();
        return _mapper.Map<IEnumerable<DepartmentDto>>(departments);
    }

    public async Task<PaginatedResult<DepartmentDto>> GetPaginatedAsync(PaginationRequest request)
    {
        var paginatedDepartments = await _unitOfWork.Departments.GetPaginatedAsync(request);
        
        var items = new List<DepartmentDto>();
        foreach (var dept in paginatedDepartments.Items)
        {
            var dto = _mapper.Map<DepartmentDto>(dept);
            dto.EmployeeCount = await _unitOfWork.Employees.GetCountByDepartmentAsync(dept.Id);
            items.Add(dto);
        }

        return new PaginatedResult<DepartmentDto>
        {
            Items = items,
            TotalCount = paginatedDepartments.TotalCount,
            PageNumber = paginatedDepartments.PageNumber,
            PageSize = paginatedDepartments.PageSize
        };
    }

    public async Task<DepartmentDto> CreateAsync(CreateDepartmentDto dto, string? createdBy, string? ipAddress)
    {
        // Check for duplicates
        var existingByName = await _unitOfWork.Departments.GetByNameAsync(dto.Name.Trim());
        if (existingByName != null)
            throw new ArgumentException($"Department with name '{dto.Name}' already exists.");

        var existingByCode = await _unitOfWork.Departments.GetByCodeAsync(dto.Code.Trim());
        if (existingByCode != null)
            throw new ArgumentException($"Department with code '{dto.Code}' already exists.");

        var department = _mapper.Map<Department>(dto);
        department.CreatedAt = DateTime.UtcNow;
        department.CreatedBy = createdBy;
        department.IsActive = true;

        await _unitOfWork.Departments.AddAsync(department);
        await _unitOfWork.SaveChangesAsync();

        await _auditService.LogAsync(
            null, // Extract UserId in controller
            "Create",
            "Department",
            department.Id.ToString(),
            null,
            dto,
            ipAddress);

        return _mapper.Map<DepartmentDto>(department);
    }

    public async Task<DepartmentDto> UpdateAsync(UpdateDepartmentDto dto, string? updatedBy, string? ipAddress)
    {
        var department = await _unitOfWork.Departments.GetByIdAsync(dto.Id);
        if (department == null)
            throw new KeyNotFoundException($"Department with ID {dto.Id} not found.");

        // Check for duplicate name
        var existingByName = await _unitOfWork.Departments.GetByNameAsync(dto.Name.Trim());
        if (existingByName != null && existingByName.Id != dto.Id)
            throw new ArgumentException($"Department with name '{dto.Name}' already exists.");

        // Check for duplicate code
        var existingByCode = await _unitOfWork.Departments.GetByCodeAsync(dto.Code.Trim());
        if (existingByCode != null && existingByCode.Id != dto.Id)
            throw new ArgumentException($"Department with code '{dto.Code}' already exists.");

        // If deactivating, ensure no active employees exist
        if (!dto.IsActive && department.IsActive)
        {
            var hasEmployees = await _unitOfWork.Departments.HasEmployeesAsync(department.Id);
            if (hasEmployees)
                throw new InvalidOperationException("Cannot deactivate a department that has employees assigned to it.");
        }

        var oldValues = new { department.Name, department.Code, department.Description, department.IsActive };

        _mapper.Map(dto, department);
        department.UpdatedAt = DateTime.UtcNow;
        department.UpdatedBy = updatedBy;

        _unitOfWork.Departments.Update(department);
        await _unitOfWork.SaveChangesAsync();

        await _auditService.LogAsync(
            null, // Extract UserId in controller
            "Update",
            "Department",
            department.Id.ToString(),
            oldValues,
            dto,
            ipAddress);

        return _mapper.Map<DepartmentDto>(department);
    }

    public async Task DeleteAsync(Guid id, string? deletedBy, string? ipAddress)
    {
        var department = await _unitOfWork.Departments.GetByIdAsync(id);
        if (department == null)
            throw new KeyNotFoundException($"Department with ID {id} not found.");

        var hasEmployees = await _unitOfWork.Departments.HasEmployeesAsync(id);
        if (hasEmployees)
            throw new InvalidOperationException("Cannot delete a department that has employees assigned to it. Deactivate it instead, or reassign employees first.");

        _unitOfWork.Departments.Remove(department);
        await _unitOfWork.SaveChangesAsync();

        await _auditService.LogAsync(
            null,
            "Delete",
            "Department",
            id.ToString(),
            new { department.Name, department.Code },
            null,
            ipAddress);
    }

    public async Task<bool> ToggleStatusAsync(Guid id, string? updatedBy, string? ipAddress)
    {
        var department = await _unitOfWork.Departments.GetByIdAsync(id);
        if (department == null)
            throw new KeyNotFoundException($"Department with ID {id} not found.");

        if (department.IsActive)
        {
            var hasEmployees = await _unitOfWork.Departments.HasEmployeesAsync(id);
            if (hasEmployees)
                throw new InvalidOperationException("Cannot deactivate a department that has employees assigned to it.");
        }

        department.IsActive = !department.IsActive;
        department.UpdatedAt = DateTime.UtcNow;
        department.UpdatedBy = updatedBy;

        _unitOfWork.Departments.Update(department);
        await _unitOfWork.SaveChangesAsync();

        await _auditService.LogAsync(
            null,
            "ToggleStatus",
            "Department",
            id.ToString(),
            new { IsActive = !department.IsActive },
            new { IsActive = department.IsActive },
            ipAddress);

        return department.IsActive;
    }
}
