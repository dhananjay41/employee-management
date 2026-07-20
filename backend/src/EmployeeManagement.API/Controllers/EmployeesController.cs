using EmployeeManagement.Application.Common;
using EmployeeManagement.Application.DTOs.Employee;
using EmployeeManagement.Application.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _employeeService;
    private readonly ICurrentUserService _currentUserService;
    private readonly IValidator<CreateEmployeeDto> _createValidator;
    private readonly IValidator<UpdateEmployeeDto> _updateValidator;

    public EmployeesController(
        IEmployeeService employeeService,
        ICurrentUserService currentUserService,
        IValidator<CreateEmployeeDto> createValidator,
        IValidator<UpdateEmployeeDto> updateValidator)
    {
        _employeeService = employeeService;
        _currentUserService = currentUserService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    [Authorize(Policy = "Employee.View")]
    public async Task<IActionResult> GetPaginated(
        [FromQuery] PaginationRequest request, 
        [FromQuery] Guid? departmentId,
        [FromQuery] string? status)
    {
        var result = await _employeeService.GetPaginatedAsync(request, departmentId, status);
        return Ok(ApiResponse<PaginatedResult<EmployeeDto>>.SuccessResponse(result));
    }

    [HttpGet("{id}")]
    [Authorize(Policy = "Employee.View")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _employeeService.GetByIdAsync(id);
        return Ok(ApiResponse<EmployeeDto>.SuccessResponse(result));
    }

    [HttpPost]
    [Authorize(Policy = "Employee.Create")]
    public async Task<IActionResult> Create([FromBody] CreateEmployeeDto dto)
    {
        var validationResult = await _createValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return BadRequest(ApiResponse<EmployeeDto>.FailureResponse("Validation failed", 400, errors));
        }

        var createdBy = _currentUserService.Username;
        var ipAddress = _currentUserService.IpAddress;

        var result = await _employeeService.CreateAsync(dto, createdBy, ipAddress);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<EmployeeDto>.SuccessResponse(result, "Employee created successfully"));
    }

    [HttpPut("{id}")]
    [Authorize(Policy = "Employee.Edit")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateEmployeeDto dto)
    {
        if (id != dto.Id)
            return BadRequest(ApiResponse<EmployeeDto>.FailureResponse("ID mismatch", 400));

        var validationResult = await _updateValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return BadRequest(ApiResponse<EmployeeDto>.FailureResponse("Validation failed", 400, errors));
        }

        var updatedBy = _currentUserService.Username;
        var ipAddress = _currentUserService.IpAddress;

        var result = await _employeeService.UpdateAsync(dto, updatedBy, ipAddress);
        return Ok(ApiResponse<EmployeeDto>.SuccessResponse(result, "Employee updated successfully"));
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = "Employee.Delete")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deletedBy = _currentUserService.Username;
        var ipAddress = _currentUserService.IpAddress;

        await _employeeService.DeleteAsync(id, deletedBy, ipAddress);
        return Ok(ApiResponse.SuccessResponse("Employee deleted successfully"));
    }

    [HttpPost("{id}/photo")]
    [Authorize(Policy = "Employee.Edit")]
    // Increase size limit if needed, e.g. [RequestSizeLimit(5 * 1024 * 1024)]
    public async Task<IActionResult> UploadPhoto(Guid id, IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest(ApiResponse.FailureResponse("No file uploaded", 400));

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(extension))
            return BadRequest(ApiResponse.FailureResponse("Invalid file type. Only JPG and PNG are allowed.", 400));

        if (file.Length > 5 * 1024 * 1024) // 5MB limit
            return BadRequest(ApiResponse.FailureResponse("File size exceeds 5MB limit.", 400));

        using var stream = file.OpenReadStream();
        var relativeUrl = await _employeeService.UploadPhotoAsync(id, stream, file.FileName, file.ContentType);

        return Ok(ApiResponse<string>.SuccessResponse(relativeUrl, "Photo uploaded successfully"));
    }

    [HttpGet("export/excel")]
    [Authorize(Policy = "Employee.Export")]
    public async Task<IActionResult> ExportToExcel([FromQuery] Guid? departmentId, [FromQuery] string? status)
    {
        var fileBytes = await _employeeService.ExportToExcelAsync(departmentId, status);
        return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Employees.xlsx");
    }

    [HttpGet("{id}/export/pdf")]
    [Authorize(Policy = "Employee.Export")]
    public async Task<IActionResult> ExportToPdf(Guid id)
    {
        var fileBytes = await _employeeService.ExportToPdfAsync(id);
        return File(fileBytes, "application/pdf", $"Employee_{id}.pdf");
    }
}
