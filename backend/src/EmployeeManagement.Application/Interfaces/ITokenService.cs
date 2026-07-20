using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Application.Interfaces;

/// <summary>
/// Service interface for JWT token generation and validation.
/// </summary>
public interface ITokenService
{
    string GenerateAccessToken(User user, IEnumerable<string> permissions);
    RefreshToken GenerateRefreshToken(Guid userId, string ipAddress);
}
