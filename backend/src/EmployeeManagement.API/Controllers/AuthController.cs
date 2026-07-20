using EmployeeManagement.Application.Common;
using EmployeeManagement.Application.DTOs.Auth;
using EmployeeManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers;

/// <summary>
/// Handles authentication operations: login, token refresh, logout, password management.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ICurrentUserService _currentUserService;

    public AuthController(IAuthService authService, ICurrentUserService currentUserService)
    {
        _authService = authService;
        _currentUserService = currentUserService;
    }

    /// <summary>
    /// Authenticate user with username and password.
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<AuthResponseDto>.FailureResponse("Validation failed", 400,
                ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var result = await _authService.LoginAsync(request, ipAddress);

        if (!result.Success)
            return Unauthorized(ApiResponse<AuthResponseDto>.FailureResponse(result.Message, 401));

        return Ok(ApiResponse<AuthResponseDto>.SuccessResponse(result, result.Message));
    }

    /// <summary>
    /// Refresh JWT access token using a valid refresh token.
    /// </summary>
    [HttpPost("refresh-token")]
    [AllowAnonymous]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<AuthResponseDto>.FailureResponse("Validation failed", 400));

        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var result = await _authService.RefreshTokenAsync(request.RefreshToken, ipAddress);

        if (!result.Success)
            return Unauthorized(ApiResponse<AuthResponseDto>.FailureResponse(result.Message, 401));

        return Ok(ApiResponse<AuthResponseDto>.SuccessResponse(result, result.Message));
    }

    /// <summary>
    /// Logout and revoke the user's refresh token.
    /// </summary>
    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout([FromBody] RefreshTokenRequestDto request)
    {
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        await _authService.LogoutAsync(request.RefreshToken, ipAddress);
        return Ok(ApiResponse.SuccessResponse("Logged out successfully"));
    }

    /// <summary>
    /// Change the current user's password.
    /// </summary>
    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequestDto request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse.FailureResponse("Validation failed", 400,
                ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

        var userId = _currentUserService.UserId;
        if (!userId.HasValue)
            return Unauthorized(ApiResponse.FailureResponse("User not authenticated", 401));

        await _authService.ChangePasswordAsync(userId.Value, request);
        return Ok(ApiResponse.SuccessResponse("Password changed successfully. Please login again."));
    }

    /// <summary>
    /// Initiate forgot password flow. Logs reset token to console for development.
    /// </summary>
    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestDto request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse.FailureResponse("Validation failed", 400));

        var message = await _authService.ForgotPasswordAsync(request.Email);
        return Ok(ApiResponse.SuccessResponse(message));
    }

    /// <summary>
    /// Reset password using the token received from forgot password flow.
    /// </summary>
    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestDto request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse.FailureResponse("Validation failed", 400,
                ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

        await _authService.ResetPasswordAsync(request);
        return Ok(ApiResponse.SuccessResponse("Password reset successfully. Please login with your new password."));
    }

    /// <summary>
    /// Get current authenticated user's profile information.
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    public IActionResult GetCurrentUser()
    {
        var userInfo = new UserInfoDto
        {
            Id = _currentUserService.UserId ?? Guid.Empty,
            Username = _currentUserService.Username ?? string.Empty,
            Email = _currentUserService.Email ?? string.Empty,
            Role = _currentUserService.Role ?? string.Empty,
            Permissions = _currentUserService.Permissions.ToList()
        };

        return Ok(ApiResponse<UserInfoDto>.SuccessResponse(userInfo));
    }
}
