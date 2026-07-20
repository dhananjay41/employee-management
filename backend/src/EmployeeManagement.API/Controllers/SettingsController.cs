using EmployeeManagement.Application.Common;
using EmployeeManagement.Application.DTOs.Setting;
using EmployeeManagement.Application.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "Setting.View")]
public class SettingsController : ControllerBase
{
    private readonly ISettingService _settingService;
    private readonly ICurrentUserService _currentUserService;
    private readonly IValidator<UpdateSettingsBatchDto> _batchValidator;

    public SettingsController(
        ISettingService settingService,
        ICurrentUserService currentUserService,
        IValidator<UpdateSettingsBatchDto> batchValidator)
    {
        _settingService = settingService;
        _currentUserService = currentUserService;
        _batchValidator = batchValidator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _settingService.GetAllAsync();
        return Ok(ApiResponse<IEnumerable<SettingDto>>.SuccessResponse(result));
    }

    [HttpPut("batch")]
    [Authorize(Policy = "Setting.Edit")]
    public async Task<IActionResult> UpdateBatch([FromBody] UpdateSettingsBatchDto dto)
    {
        var validationResult = await _batchValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return BadRequest(ApiResponse.FailureResponse("Validation failed", 400, errors));
        }

        var result = await _settingService.UpdateBatchAsync(dto, _currentUserService.Username, _currentUserService.IpAddress);
        return Ok(ApiResponse<IEnumerable<SettingDto>>.SuccessResponse(result, "Settings updated successfully"));
    }
}
