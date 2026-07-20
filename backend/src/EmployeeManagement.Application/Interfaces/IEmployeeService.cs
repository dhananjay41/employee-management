using EmployeeManagement.Application.Common;
using EmployeeManagement.Application.DTOs.Employee;

namespace EmployeeManagement.Application.Interfaces;

public interface IEmployeeService
{
    Task<EmployeeDto> GetByIdAsync(Guid id);
    Task<PaginatedResult<EmployeeDto>> GetPaginatedAsync(PaginationRequest request, Guid? departmentId, string? status);
    Task<EmployeeDto> CreateAsync(CreateEmployeeDto dto, string? createdBy, string? ipAddress);
    Task<EmployeeDto> UpdateAsync(UpdateEmployeeDto dto, string? updatedBy, string? ipAddress);
    Task DeleteAsync(Guid id, string? deletedBy, string? ipAddress);
    Task<string> UploadPhotoAsync(Guid id, Stream fileStream, string fileName, string contentType);
    Task<byte[]> ExportToExcelAsync(Guid? departmentId, string? status);
    Task<byte[]> ExportToPdfAsync(Guid id);
}
