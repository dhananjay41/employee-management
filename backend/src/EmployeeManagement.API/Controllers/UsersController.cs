using EmployeeManagement.Application.Common;
using EmployeeManagement.Application.DTOs.User;
using EmployeeManagement.Application.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "User.View")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ICurrentUserService _currentUserService;
    private readonly IValidator<CreateUserDto> _createValidator;
    private readonly IValidator<UpdateUserDto> _updateValidator;
    private readonly IValidator<ResetUserPasswordDto> _resetPasswordValidator;

    public UsersController(
        IUserService userService,
        ICurrentUserService currentUserService,
        IValidator<CreateUserDto> createValidator,
        IValidator<UpdateUserDto> updateValidator,
        IValidator<ResetUserPasswordDto> resetPasswordValidator)
    {
        _userService = userService;
        _currentUserService = currentUserService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _resetPasswordValidator = resetPasswordValidator;
    }

    [HttpGet]
    public async Task<IActionResult> GetPaginated([FromQuery] PaginationRequest request)
    {
        var result = await _userService.GetPaginatedAsync(request);
        return Ok(ApiResponse<PaginatedResult<UserDto>>.SuccessResponse(result));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _userService.GetByIdAsync(id);
        return Ok(ApiResponse<UserDto>.SuccessResponse(result));
    }

    [HttpPost]
    [Authorize(Policy = "User.Create")]
    public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
    {
        var validationResult = await _createValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return BadRequest(ApiResponse<UserDto>.FailureResponse("Validation failed", 400, errors));
        }

        var createdBy = _currentUserService.Username;
        var ipAddress = _currentUserService.IpAddress;

        var result = await _userService.CreateAsync(dto, createdBy, ipAddress);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<UserDto>.SuccessResponse(result, "User created successfully"));
    }

    [HttpPut("{id}")]
    [Authorize(Policy = "User.Edit")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateUserDto dto)
    {
        if (id != dto.Id)
            return BadRequest(ApiResponse<UserDto>.FailureResponse("ID mismatch", 400));

        var validationResult = await _updateValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return BadRequest(ApiResponse<UserDto>.FailureResponse("Validation failed", 400, errors));
        }

        var updatedBy = _currentUserService.Username;
        var ipAddress = _currentUserService.IpAddress;

        var result = await _userService.UpdateAsync(dto, updatedBy, ipAddress);
        return Ok(ApiResponse<UserDto>.SuccessResponse(result, "User updated successfully"));
    }

    [HttpPatch("{id}/status")]
    [Authorize(Policy = "User.Edit")]
    public async Task<IActionResult> ToggleStatus(Guid id)
    {
        var updatedBy = _currentUserService.Username;
        var ipAddress = _currentUserService.IpAddress;

        var newStatus = await _userService.ToggleStatusAsync(id, updatedBy, ipAddress);
        return Ok(ApiResponse<bool>.SuccessResponse(newStatus, "User status updated successfully"));
    }

    [HttpPost("{id}/reset-password")]
    [Authorize(Policy = "User.Edit")]
    public async Task<IActionResult> ResetPassword(Guid id, [FromBody] ResetUserPasswordDto dto)
    {
        if (id != dto.UserId)
            return BadRequest(ApiResponse.FailureResponse("ID mismatch", 400));

        var validationResult = await _resetPasswordValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return BadRequest(ApiResponse.FailureResponse("Validation failed", 400, errors));
        }

        var updatedBy = _currentUserService.Username;
        var ipAddress = _currentUserService.IpAddress;

        await _userService.ResetPasswordAsync(dto, updatedBy, ipAddress);
        return Ok(ApiResponse.SuccessResponse("User password reset successfully"));
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = "User.Delete")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deletedBy = _currentUserService.Username;
        var ipAddress = _currentUserService.IpAddress;

        await _userService.DeleteAsync(id, deletedBy, ipAddress);
        return Ok(ApiResponse.SuccessResponse("User deleted successfully"));
    }
}
