using AutoMapper;
using EmployeeManagement.Application.DTOs.Setting;
using EmployeeManagement.Application.Interfaces;

namespace EmployeeManagement.Application.Services;

public class SettingService : ISettingService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IAuditService _auditService;

    public SettingService(IUnitOfWork unitOfWork, IMapper mapper, IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _auditService = auditService;
    }

    public async Task<IEnumerable<SettingDto>> GetAllAsync()
    {
        var settings = await _unitOfWork.Settings.GetAllAsync();
        return _mapper.Map<IEnumerable<SettingDto>>(settings.OrderBy(s => s.Group).ThenBy(s => s.Key));
    }

    public async Task<IEnumerable<SettingDto>> GetByGroupAsync(string group)
    {
        var settings = await _unitOfWork.Settings.GetByGroupAsync(group);
        return _mapper.Map<IEnumerable<SettingDto>>(settings.OrderBy(s => s.Key));
    }

    public async Task<SettingDto> UpdateAsync(UpdateSettingDto dto, string? updatedBy, string? ipAddress)
    {
        var setting = await _unitOfWork.Settings.GetByKeyAsync(dto.Key);
        if (setting == null)
            throw new KeyNotFoundException($"Setting with key '{dto.Key}' not found.");

        var oldValues = new { setting.Value };
        
        setting.Value = dto.Value;
        setting.UpdatedAt = DateTime.UtcNow;
        setting.UpdatedBy = updatedBy;

        _unitOfWork.Settings.Update(setting);
        await _unitOfWork.SaveChangesAsync();

        await _auditService.LogAsync(null, "Update", "Setting", setting.Id.ToString(), oldValues, new { setting.Value }, ipAddress);
        
        return _mapper.Map<SettingDto>(setting);
    }

    public async Task<IEnumerable<SettingDto>> UpdateBatchAsync(UpdateSettingsBatchDto dto, string? updatedBy, string? ipAddress)
    {
        var updatedSettings = new List<SettingDto>();
        
        foreach (var update in dto.Settings)
        {
            var setting = await _unitOfWork.Settings.GetByKeyAsync(update.Key);
            if (setting != null && setting.Value != update.Value)
            {
                var oldValues = new { setting.Value };
                setting.Value = update.Value;
                setting.UpdatedAt = DateTime.UtcNow;
                setting.UpdatedBy = updatedBy;
                
                _unitOfWork.Settings.Update(setting);
                await _auditService.LogAsync(null, "Update", "Setting", setting.Id.ToString(), oldValues, new { setting.Value }, ipAddress);
                
                updatedSettings.Add(_mapper.Map<SettingDto>(setting));
            }
        }

        if (updatedSettings.Any())
        {
            await _unitOfWork.SaveChangesAsync();
        }

        return updatedSettings;
    }
}
