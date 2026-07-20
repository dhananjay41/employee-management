using EmployeeManagement.Application.Common;
using EmployeeManagement.Application.DTOs.Role;
using EmployeeManagement.Application.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "Role.View")]
public class RolesController : ControllerBase
{
    private readonly IRoleService _roleService;
    private readonly ICurrentUserService _currentUserService;
    private readonly IValidator<CreateRoleDto> _createValidator;
    private readonly IValidator<UpdateRoleDto> _updateValidator;

    public RolesController(
        IRoleService roleService,
        ICurrentUserService currentUserService,
        IValidator<CreateRoleDto> createValidator,
        IValidator<UpdateRoleDto> updateValidator)
    {
        _roleService = roleService;
        _currentUserService = currentUserService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    public async Task<IActionResult> GetPaginated([FromQuery] PaginationRequest request)
    {
        var result = await _roleService.GetPaginatedAsync(request);
        return Ok(ApiResponse<PaginatedResult<RoleDto>>.SuccessResponse(result));
    }

    [HttpGet("active")]
    [AllowAnonymous] // Needed for User Form which might just require authentication, but let's keep it open for authenticated users
    public async Task<IActionResult> GetActive()
    {
        var result = await _roleService.GetAllActiveAsync();
        return Ok(ApiResponse<IEnumerable<RoleDto>>.SuccessResponse(result));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _roleService.GetByIdAsync(id);
        return Ok(ApiResponse<RoleDto>.SuccessResponse(result));
    }

    [HttpPost]
    [Authorize(Policy = "Role.Create")]
    public async Task<IActionResult> Create([FromBody] CreateRoleDto dto)
    {
        var validationResult = await _createValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return BadRequest(ApiResponse<RoleDto>.FailureResponse("Validation failed", 400, errors));
        }

        var result = await _roleService.CreateAsync(dto, _currentUserService.Username, _currentUserService.IpAddress);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<RoleDto>.SuccessResponse(result, "Role created"));
    }

    [HttpPut("{id}")]
    [Authorize(Policy = "Role.Edit")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateRoleDto dto)
    {
        if (id != dto.Id) return BadRequest(ApiResponse.FailureResponse("ID mismatch", 400));
        
        var validationResult = await _updateValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return BadRequest(ApiResponse<RoleDto>.FailureResponse("Validation failed", 400, errors));
        }

        var result = await _roleService.UpdateAsync(dto, _currentUserService.Username, _currentUserService.IpAddress);
        return Ok(ApiResponse<RoleDto>.SuccessResponse(result, "Role updated"));
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = "Role.Delete")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _roleService.DeleteAsync(id, _currentUserService.Username, _currentUserService.IpAddress);
        return Ok(ApiResponse.SuccessResponse("Role deleted"));
    }

    [HttpGet("permissions")]
    public async Task<IActionResult> GetAllPermissions()
    {
        var perms = await _roleService.GetAllPermissionsAsync();
        return Ok(ApiResponse<IEnumerable<PermissionDto>>.SuccessResponse(perms));
    }
}
