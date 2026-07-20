using EmployeeManagement.Application.Common;
using EmployeeManagement.Application.DTOs.User;

namespace EmployeeManagement.Application.Interfaces;

public interface IUserService
{
    Task<UserDto> GetByIdAsync(Guid id);
    Task<PaginatedResult<UserDto>> GetPaginatedAsync(PaginationRequest request);
    Task<UserDto> CreateAsync(CreateUserDto dto, string? createdBy, string? ipAddress);
    Task<UserDto> UpdateAsync(UpdateUserDto dto, string? updatedBy, string? ipAddress);
    Task DeleteAsync(Guid id, string? deletedBy, string? ipAddress);
    Task<bool> ToggleStatusAsync(Guid id, string? updatedBy, string? ipAddress);
    Task ResetPasswordAsync(ResetUserPasswordDto dto, string? updatedBy, string? ipAddress);
}
