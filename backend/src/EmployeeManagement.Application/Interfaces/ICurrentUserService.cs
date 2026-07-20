namespace EmployeeManagement.Application.Interfaces;

/// <summary>
/// Service interface for accessing the currently authenticated user's context.
/// </summary>
public interface ICurrentUserService
{
    Guid? UserId { get; }
    string? Username { get; }
    string? Email { get; }
    string? Role { get; }
    IEnumerable<string> Permissions { get; }
    bool IsAuthenticated { get; }
    string? IpAddress { get; }
}
