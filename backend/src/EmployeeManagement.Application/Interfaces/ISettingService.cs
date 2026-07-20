using EmployeeManagement.Application.DTOs.Setting;

namespace EmployeeManagement.Application.Interfaces;

public interface ISettingService
{
    Task<IEnumerable<SettingDto>> GetAllAsync();
    Task<IEnumerable<SettingDto>> GetByGroupAsync(string group);
    Task<SettingDto> UpdateAsync(UpdateSettingDto dto, string? updatedBy, string? ipAddress);
    Task<IEnumerable<SettingDto>> UpdateBatchAsync(UpdateSettingsBatchDto dto, string? updatedBy, string? ipAddress);
}
