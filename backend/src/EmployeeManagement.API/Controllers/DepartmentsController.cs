using EmployeeManagement.Application.Common;
using EmployeeManagement.Application.DTOs.Department;
using EmployeeManagement.Application.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize] // Requires valid JWT
public class DepartmentsController : ControllerBase
{
    private readonly IDepartmentService _departmentService;
    private readonly ICurrentUserService _currentUserService;
    private readonly IValidator<CreateDepartmentDto> _createValidator;
    private readonly IValidator<UpdateDepartmentDto> _updateValidator;

    public DepartmentsController(
        IDepartmentService departmentService,
        ICurrentUserService currentUserService,
        IValidator<CreateDepartmentDto> createValidator,
        IValidator<UpdateDepartmentDto> updateValidator)
    {
        _departmentService = departmentService;
        _currentUserService = currentUserService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    [Authorize(Policy = "Department.View")]
    public async Task<IActionResult> GetPaginated([FromQuery] PaginationRequest request)
    {
        var result = await _departmentService.GetPaginatedAsync(request);
        return Ok(ApiResponse<PaginatedResult<DepartmentDto>>.SuccessResponse(result));
    }

    [HttpGet("active")]
    [Authorize(Policy = "Department.View")]
    public async Task<IActionResult> GetActive()
    {
        var result = await _departmentService.GetActiveDepartmentsAsync();
        return Ok(ApiResponse<IEnumerable<DepartmentDto>>.SuccessResponse(result));
    }

    [HttpGet("{id}")]
    [Authorize(Policy = "Department.View")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _departmentService.GetByIdAsync(id);
        return Ok(ApiResponse<DepartmentDto>.SuccessResponse(result));
    }

    [HttpPost]
    [Authorize(Policy = "Department.Create")]
    public async Task<IActionResult> Create([FromBody] CreateDepartmentDto dto)
    {
        var validationResult = await _createValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return BadRequest(ApiResponse<DepartmentDto>.FailureResponse("Validation failed", 400, errors));
        }

        var createdBy = _currentUserService.Username;
        var ipAddress = _currentUserService.IpAddress;

        var result = await _departmentService.CreateAsync(dto, createdBy, ipAddress);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<DepartmentDto>.SuccessResponse(result, "Department created successfully"));
    }

    [HttpPut("{id}")]
    [Authorize(Policy = "Department.Edit")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateDepartmentDto dto)
    {
        if (id != dto.Id)
            return BadRequest(ApiResponse<DepartmentDto>.FailureResponse("ID mismatch", 400));

        var validationResult = await _updateValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return BadRequest(ApiResponse<DepartmentDto>.FailureResponse("Validation failed", 400, errors));
        }

        var updatedBy = _currentUserService.Username;
        var ipAddress = _currentUserService.IpAddress;

        var result = await _departmentService.UpdateAsync(dto, updatedBy, ipAddress);
        return Ok(ApiResponse<DepartmentDto>.SuccessResponse(result, "Department updated successfully"));
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = "Department.Delete")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deletedBy = _currentUserService.Username;
        var ipAddress = _currentUserService.IpAddress;

        await _departmentService.DeleteAsync(id, deletedBy, ipAddress);
        return Ok(ApiResponse.SuccessResponse("Department deleted successfully"));
    }

    [HttpPatch("{id}/toggle-status")]
    [Authorize(Policy = "Department.Edit")]
    public async Task<IActionResult> ToggleStatus(Guid id)
    {
        var updatedBy = _currentUserService.Username;
        var ipAddress = _currentUserService.IpAddress;

        var isActive = await _departmentService.ToggleStatusAsync(id, updatedBy, ipAddress);
        var statusMsg = isActive ? "activated" : "deactivated";
        
        return Ok(ApiResponse.SuccessResponse($"Department {statusMsg} successfully"));
    }
}
