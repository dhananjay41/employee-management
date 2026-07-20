using AutoMapper;
using EmployeeManagement.Application.Common;
using EmployeeManagement.Application.DTOs.User;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Application.Services;

public class UserService : IUserService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IPasswordService _passwordService;
    private readonly IAuditService _auditService;

    public UserService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IPasswordService passwordService,
        IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _passwordService = passwordService;
        _auditService = auditService;
    }

    public async Task<UserDto> GetByIdAsync(Guid id)
    {
        var user = await _unitOfWork.Users.GetByIdWithRoleAsync(id);
        if (user == null)
            throw new KeyNotFoundException($"User with ID {id} not found.");

        return _mapper.Map<UserDto>(user);
    }

    public async Task<PaginatedResult<UserDto>> GetPaginatedAsync(PaginationRequest request)
    {
        var paginatedUsers = await _unitOfWork.Users.GetPaginatedAsync(request);
        
        return new PaginatedResult<UserDto>
        {
            Items = _mapper.Map<List<UserDto>>(paginatedUsers.Items),
            TotalCount = paginatedUsers.TotalCount,
            PageNumber = paginatedUsers.PageNumber,
            PageSize = paginatedUsers.PageSize
        };
    }

    public async Task<UserDto> CreateAsync(CreateUserDto dto, string? createdBy, string? ipAddress)
    {
        // Check duplicate username
        var existingUsername = await _unitOfWork.Users.GetByUsernameAsync(dto.Username.Trim());
        if (existingUsername != null)
            throw new ArgumentException($"Username '{dto.Username}' is already taken.");

        // Check duplicate email
        var existingEmail = await _unitOfWork.Users.GetByEmailAsync(dto.Email.Trim());
        if (existingEmail != null)
            throw new ArgumentException($"Email '{dto.Email}' is already registered.");

        // Validate Role
        var role = await _unitOfWork.Roles.GetByIdAsync(dto.RoleId);
        if (role == null)
            throw new ArgumentException($"Role with ID {dto.RoleId} not found.");

        var user = _mapper.Map<User>(dto);
        var passwordData = _passwordService.HashPassword(dto.Password);
        user.PasswordHash = passwordData.hash;
        user.PasswordSalt = passwordData.salt;
        user.IsActive = true;
        user.CreatedAt = DateTime.UtcNow;
        user.CreatedBy = createdBy;

        await _unitOfWork.Users.AddAsync(user);
        await _unitOfWork.SaveChangesAsync();

        await _auditService.LogAsync(
            null, 
            "Create",
            "User",
            user.Id.ToString(),
            null,
            new { dto.Username, dto.Email, dto.RoleId },
            ipAddress);

        return await GetByIdAsync(user.Id);
    }

    public async Task<UserDto> UpdateAsync(UpdateUserDto dto, string? updatedBy, string? ipAddress)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(dto.Id);
        if (user == null)
            throw new KeyNotFoundException($"User with ID {dto.Id} not found.");

        // Prevent admin lockout
        if (user.Username.Equals("admin", StringComparison.OrdinalIgnoreCase) && !dto.IsActive)
            throw new InvalidOperationException("Cannot deactivate the system admin user.");

        // Check duplicate email
        var existingEmail = await _unitOfWork.Users.GetByEmailAsync(dto.Email.Trim());
        if (existingEmail != null && existingEmail.Id != dto.Id)
            throw new ArgumentException($"Email '{dto.Email}' is already registered to another user.");

        // Validate Role
        var role = await _unitOfWork.Roles.GetByIdAsync(dto.RoleId);
        if (role == null)
            throw new ArgumentException($"Role with ID {dto.RoleId} not found.");

        var oldValues = new { user.Email, user.RoleId, user.IsActive };

        user.Email = dto.Email.Trim();
        user.RoleId = dto.RoleId;
        user.IsActive = dto.IsActive;
        user.UpdatedAt = DateTime.UtcNow;
        user.UpdatedBy = updatedBy;

        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync();

        await _auditService.LogAsync(
            null,
            "Update",
            "User",
            user.Id.ToString(),
            oldValues,
            new { dto.Email, dto.RoleId, dto.IsActive },
            ipAddress);

        return await GetByIdAsync(user.Id);
    }

    public async Task DeleteAsync(Guid id, string? deletedBy, string? ipAddress)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(id);
        if (user == null)
            throw new KeyNotFoundException($"User with ID {id} not found.");

        if (user.Username.Equals("admin", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Cannot delete the system admin user.");

        _unitOfWork.Users.Remove(user);
        await _unitOfWork.SaveChangesAsync();

        await _auditService.LogAsync(
            null,
            "Delete",
            "User",
            id.ToString(),
            new { user.Username, user.Email },
            null,
            ipAddress);
    }

    public async Task<bool> ToggleStatusAsync(Guid id, string? updatedBy, string? ipAddress)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(id);
        if (user == null)
            throw new KeyNotFoundException($"User with ID {id} not found.");

        if (user.Username.Equals("admin", StringComparison.OrdinalIgnoreCase) && user.IsActive)
            throw new InvalidOperationException("Cannot deactivate the system admin user.");

        user.IsActive = !user.IsActive;
        user.UpdatedAt = DateTime.UtcNow;
        user.UpdatedBy = updatedBy;

        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync();

        await _auditService.LogAsync(
            null,
            "ToggleStatus",
            "User",
            id.ToString(),
            new { IsActive = !user.IsActive },
            new { IsActive = user.IsActive },
            ipAddress);

        return user.IsActive;
    }

    public async Task ResetPasswordAsync(ResetUserPasswordDto dto, string? updatedBy, string? ipAddress)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(dto.UserId);
        if (user == null)
            throw new KeyNotFoundException($"User with ID {dto.UserId} not found.");

        var passwordData = _passwordService.HashPassword(dto.NewPassword);
        user.PasswordHash = passwordData.hash;
        user.PasswordSalt = passwordData.salt;
        user.MustChangePassword = dto.MustChangePassword;
        user.UpdatedAt = DateTime.UtcNow;
        user.UpdatedBy = updatedBy;

        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync();

        await _auditService.LogAsync(
            null,
            "AdminResetPassword",
            "User",
            user.Id.ToString(),
            null,
            new { MustChangePassword = dto.MustChangePassword },
            ipAddress);
    }
}
