using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Application.DTOs.Auth;
using EmployeeManagement.Infrastructure.Services;
using Moq;
using Xunit;
using FluentAssertions;

namespace EmployeeManagement.UnitTests.Services;

/// <summary>
/// Unit tests for the PasswordService.
/// </summary>
public class PasswordServiceTests
{
    private readonly PasswordService _passwordService;

    public PasswordServiceTests()
    {
        _passwordService = new PasswordService();
    }

    [Fact]
    public void HashPassword_ShouldReturnDifferentHashAndSalt()
    {
        // Act
        var (hash1, salt1) = _passwordService.HashPassword("TestPassword123!");
        var (hash2, salt2) = _passwordService.HashPassword("TestPassword123!");

        // Assert - same password should produce different hashes due to random salt
        hash1.Should().NotBe(hash2);
        salt1.Should().NotBe(salt2);
    }

    [Fact]
    public void VerifyPassword_ShouldReturnTrue_WhenPasswordMatches()
    {
        // Arrange
        var password = "SecurePass@123";
        var (hash, salt) = _passwordService.HashPassword(password);

        // Act
        var result = _passwordService.VerifyPassword(password, hash, salt);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void VerifyPassword_ShouldReturnFalse_WhenPasswordDoesNotMatch()
    {
        // Arrange
        var (hash, salt) = _passwordService.HashPassword("CorrectPassword@1");

        // Act
        var result = _passwordService.VerifyPassword("WrongPassword@1", hash, salt);

        // Assert
        result.Should().BeFalse();
    }

    [Theory]
    [InlineData("Ab1!", false)]             // Too short
    [InlineData("abcdefgh1!", false)]       // No uppercase
    [InlineData("ABCDEFGH1!", false)]       // No lowercase
    [InlineData("Abcdefgh!@", false)]       // No digit
    [InlineData("Abcdefgh12", false)]       // No special char
    [InlineData("Abcdefg1!", true)]         // Valid (9 chars)
    [InlineData("Admin@123456", true)]      // Valid (default admin)
    [InlineData("", false)]                 // Empty
    [InlineData("   ", false)]              // Whitespace
    public void MeetsPasswordPolicy_ShouldValidateCorrectly(string password, bool expected)
    {
        // Act
        var result = _passwordService.MeetsPasswordPolicy(password);

        // Assert
        result.Should().Be(expected);
    }
}
