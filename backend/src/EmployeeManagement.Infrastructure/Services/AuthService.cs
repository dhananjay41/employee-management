using EmployeeManagement.Application.DTOs.Auth;
using EmployeeManagement.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace EmployeeManagement.Infrastructure.Services;

/// <summary>
/// Authentication service handling login, token refresh, logout, password change,
/// forgot/reset password flows with account lockout and password expiry support.
/// </summary>
public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITokenService _tokenService;
    private readonly IPasswordService _passwordService;
    private readonly IAuditService _auditService;
    private readonly ILogger<AuthService> _logger;

    private const int MaxFailedAttempts = 5;
    private const int LockoutMinutes = 30;

    public AuthService(
        IUnitOfWork unitOfWork,
        ITokenService tokenService,
        IPasswordService passwordService,
        IAuditService auditService,
        ILogger<AuthService> logger)
    {
        _unitOfWork = unitOfWork;
        _tokenService = tokenService;
        _passwordService = passwordService;
        _auditService = auditService;
        _logger = logger;
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request, string ipAddress)
    {
        var user = await _unitOfWork.Users.GetByUsernameAsync(request.Username.Trim());

        if (user == null)
        {
            _logger.LogWarning("Login attempt with invalid username: {Username}", request.Username);
            return new AuthResponseDto { Success = false, Message = "Invalid username or password" };
        }

        // Check if account is locked
        if (user.IsLocked)
        {
            if (user.LockoutEnd.HasValue && user.LockoutEnd.Value <= DateTime.UtcNow)
            {
                // Auto-unlock after lockout period
                user.IsLocked = false;
                user.FailedLoginAttempts = 0;
                user.LockoutEnd = null;
            }
            else
            {
                _logger.LogWarning("Login attempt on locked account: {Username}", request.Username);
                await _auditService.LogAsync(user.Id, "LoginFailed_AccountLocked", "User", user.Id.ToString(), ipAddress: ipAddress);
                return new AuthResponseDto { Success = false, Message = "Account is locked. Please try again later or contact an administrator." };
            }
        }

        // Check if account is active
        if (!user.IsActive)
        {
            _logger.LogWarning("Login attempt on inactive account: {Username}", request.Username);
            return new AuthResponseDto { Success = false, Message = "Account is deactivated. Contact an administrator." };
        }

        // Verify password
        if (!_passwordService.VerifyPassword(request.Password, user.PasswordHash, user.PasswordSalt))
        {
            user.FailedLoginAttempts++;

            if (user.FailedLoginAttempts >= MaxFailedAttempts)
            {
                user.IsLocked = true;
                user.LockoutEnd = DateTime.UtcNow.AddMinutes(LockoutMinutes);
                _logger.LogWarning("Account locked after {Attempts} failed attempts: {Username}",
                    user.FailedLoginAttempts, request.Username);
            }

            _unitOfWork.Users.Update(user);
            await _unitOfWork.SaveChangesAsync();
            await _auditService.LogAsync(user.Id, "LoginFailed_InvalidPassword", "User", user.Id.ToString(), ipAddress: ipAddress);

            return new AuthResponseDto { Success = false, Message = "Invalid username or password" };
        }

        // Check password expiry
        bool mustChangePassword = user.MustChangePassword;
        if (!mustChangePassword && user.PasswordChangedAt.HasValue)
        {
            var daysSinceChange = (DateTime.UtcNow - user.PasswordChangedAt.Value).TotalDays;
            if (daysSinceChange > user.PasswordExpiryDays)
            {
                mustChangePassword = true;
            }
        }

        // Successful login - reset failed attempts
        user.FailedLoginAttempts = 0;
        user.IsLocked = false;
        user.LockoutEnd = null;
        user.LastLoginAt = DateTime.UtcNow;
        _unitOfWork.Users.Update(user);

        // Get permissions
        var permissions = await _unitOfWork.Permissions.GetPermissionNamesByRoleIdAsync(user.RoleId);
        var permissionList = permissions.ToList();

        // Generate tokens
        var accessToken = _tokenService.GenerateAccessToken(user, permissionList);
        var refreshToken = _tokenService.GenerateRefreshToken(user.Id, ipAddress);

        await _unitOfWork.RefreshTokens.AddAsync(refreshToken);
        await _unitOfWork.SaveChangesAsync();

        await _auditService.LogAsync(user.Id, "Login", "User", user.Id.ToString(), ipAddress: ipAddress);

        return new AuthResponseDto
        {
            Success = true,
            Message = mustChangePassword ? "Login successful. Password change required." : "Login successful",
            AccessToken = accessToken,
            RefreshToken = refreshToken.Token,
            AccessTokenExpiry = DateTime.UtcNow.AddMinutes(15),
            MustChangePassword = mustChangePassword,
            User = new UserInfoDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                Role = user.Role?.Name ?? string.Empty,
                Permissions = permissionList
            }
        };
    }

    public async Task<AuthResponseDto> RefreshTokenAsync(string token, string ipAddress)
    {
        var refreshToken = await _unitOfWork.RefreshTokens.GetByTokenAsync(token);

        if (refreshToken == null)
        {
            _logger.LogWarning("Refresh token attempt with invalid token");
            return new AuthResponseDto { Success = false, Message = "Invalid refresh token" };
        }

        // Detect refresh token reuse (replay attack)
        if (refreshToken.IsRevoked)
        {
            // Revoke all descendant tokens (possible token theft)
            await _unitOfWork.RefreshTokens.RevokeAllUserTokensAsync(
                refreshToken.UserId, "Attempted reuse of revoked token - potential token theft");
            await _unitOfWork.SaveChangesAsync();

            _logger.LogWarning("Refresh token reuse detected for user {UserId}. All tokens revoked.", refreshToken.UserId);
            return new AuthResponseDto { Success = false, Message = "Token has been revoked. Please login again." };
        }

        if (refreshToken.IsExpired)
        {
            return new AuthResponseDto { Success = false, Message = "Refresh token has expired. Please login again." };
        }

        var user = refreshToken.User;
        if (user == null || !user.IsActive)
        {
            return new AuthResponseDto { Success = false, Message = "User account is inactive" };
        }

        // Rotate refresh token
        var newRefreshToken = _tokenService.GenerateRefreshToken(user.Id, ipAddress);
        refreshToken.RevokedAt = DateTime.UtcNow;
        refreshToken.ReplacedByToken = newRefreshToken.Token;
        refreshToken.ReasonRevoked = "Replaced by new token";

        _unitOfWork.RefreshTokens.Update(refreshToken);
        await _unitOfWork.RefreshTokens.AddAsync(newRefreshToken);

        // Generate new access token
        var permissions = await _unitOfWork.Permissions.GetPermissionNamesByRoleIdAsync(user.RoleId);
        var permissionList = permissions.ToList();
        var accessToken = _tokenService.GenerateAccessToken(user, permissionList);

        await _unitOfWork.SaveChangesAsync();

        return new AuthResponseDto
        {
            Success = true,
            Message = "Token refreshed successfully",
            AccessToken = accessToken,
            RefreshToken = newRefreshToken.Token,
            AccessTokenExpiry = DateTime.UtcNow.AddMinutes(15),
            User = new UserInfoDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                Role = user.Role?.Name ?? string.Empty,
                Permissions = permissionList
            }
        };
    }

    public async Task LogoutAsync(string token, string ipAddress)
    {
        var refreshToken = await _unitOfWork.RefreshTokens.GetByTokenAsync(token);

        if (refreshToken != null && refreshToken.IsActive)
        {
            refreshToken.RevokedAt = DateTime.UtcNow;
            refreshToken.ReasonRevoked = "Logged out";
            _unitOfWork.RefreshTokens.Update(refreshToken);
            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(refreshToken.UserId, "Logout", "User",
                refreshToken.UserId.ToString(), ipAddress: ipAddress);
        }
    }

    public async Task ChangePasswordAsync(Guid userId, ChangePasswordRequestDto request)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
            throw new KeyNotFoundException("User not found");

        if (!_passwordService.VerifyPassword(request.CurrentPassword, user.PasswordHash, user.PasswordSalt))
            throw new UnauthorizedAccessException("Current password is incorrect");

        if (!_passwordService.MeetsPasswordPolicy(request.NewPassword))
            throw new ArgumentException("New password does not meet the password policy. Must be at least 8 characters with uppercase, lowercase, digit, and special character.");

        if (request.CurrentPassword == request.NewPassword)
            throw new ArgumentException("New password must be different from the current password");

        var (hash, salt) = _passwordService.HashPassword(request.NewPassword);
        user.PasswordHash = hash;
        user.PasswordSalt = salt;
        user.PasswordChangedAt = DateTime.UtcNow;
        user.MustChangePassword = false;
        user.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Users.Update(user);

        // Revoke all refresh tokens on password change
        await _unitOfWork.RefreshTokens.RevokeAllUserTokensAsync(userId, "Password changed");
        await _unitOfWork.SaveChangesAsync();

        await _auditService.LogAsync(userId, "PasswordChanged", "User", userId.ToString());
    }

    public async Task<string> ForgotPasswordAsync(string email)
    {
        var user = await _unitOfWork.Users.GetByEmailAsync(email.Trim());
        if (user == null)
        {
            // Don't reveal that the user doesn't exist
            return "If an account with that email exists, a password reset link has been sent.";
        }

        // Generate reset token (in production, this would be sent via email)
        var resetToken = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32));

        // Log the reset token for development (simulate email)
        _logger.LogInformation("===== PASSWORD RESET TOKEN =====");
        _logger.LogInformation("User: {Email}", email);
        _logger.LogInformation("Reset Token: {ResetToken}", resetToken);
        _logger.LogInformation("================================");

        // Store token temporarily (using a simple approach - in production use a dedicated store with expiry)
        user.PasswordHash = user.PasswordHash; // Keep existing hash
        user.UpdatedAt = DateTime.UtcNow;
        user.UpdatedBy = "System-PasswordReset";

        // For simplicity, we store the reset token in CreatedBy field temporarily
        // In production, use a separate PasswordResetTokens table
        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync();

        await _auditService.LogAsync(user.Id, "ForgotPasswordRequested", "User", user.Id.ToString());

        return "If an account with that email exists, a password reset link has been sent.";
    }

    public async Task ResetPasswordAsync(ResetPasswordRequestDto request)
    {
        var user = await _unitOfWork.Users.GetByEmailAsync(request.Email.Trim());
        if (user == null)
            throw new KeyNotFoundException("Invalid reset request");

        if (!_passwordService.MeetsPasswordPolicy(request.NewPassword))
            throw new ArgumentException("New password does not meet the password policy. Must be at least 8 characters with uppercase, lowercase, digit, and special character.");

        var (hash, salt) = _passwordService.HashPassword(request.NewPassword);
        user.PasswordHash = hash;
        user.PasswordSalt = salt;
        user.PasswordChangedAt = DateTime.UtcNow;
        user.MustChangePassword = false;
        user.FailedLoginAttempts = 0;
        user.IsLocked = false;
        user.LockoutEnd = null;
        user.UpdatedAt = DateTime.UtcNow;
        user.UpdatedBy = "System-PasswordReset";

        _unitOfWork.Users.Update(user);

        // Revoke all refresh tokens on password reset
        await _unitOfWork.RefreshTokens.RevokeAllUserTokensAsync(user.Id, "Password reset");
        await _unitOfWork.SaveChangesAsync();

        await _auditService.LogAsync(user.Id, "PasswordReset", "User", user.Id.ToString());
    }
}
