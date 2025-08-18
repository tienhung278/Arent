using Arent.HealthManagement.Application.Tests.Common;
using Arent.HealthManagement.Application.UseCases.Users.Commands.LoginUser;
using FluentAssertions;
using Moq;

namespace Arent.HealthManagement.Application.Tests.UseCases.Users.Commands.LoginUser;

public class LoginUserCommandHandlerTests : TestBase
{
    private readonly LoginUserCommandHandler _handler;

    public LoginUserCommandHandlerTests()
    {
        _handler = new LoginUserCommandHandler(
            UserRepository,
            MockAuthService.Object,
            UnitOfWork);
    }

    [Fact]
    public async Task Handle_WithValidCredentials_ShouldReturnSuccessWithLoginResponse()
    {
        // Arrange
        var command = new LoginUserCommand
        {
            UsernameOrEmail = "test1@example.com",
            Password = "password123"
        };

        // Setup auth service mocks
        MockAuthService.Setup(x => x.VerifyPasswordAsync("password123", "password-hash-1"))
            .ReturnsAsync(true);

        var jwtToken = "jwt-token-123";
        MockAuthService.Setup(x => x.GenerateJwtTokenAsync(1))
            .ReturnsAsync(jwtToken);

        var refreshToken = "new-refresh-token";
        MockAuthService.Setup(x => x.GenerateRefreshTokenAsync())
            .ReturnsAsync(refreshToken);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.UserId.Should().Be(1);
        result.Value.Email.Should().Be("test1@example.com");
        result.Value.Username.Should().Be("Test User 1");
        result.Value.Token.Should().Be(jwtToken);
        result.Value.RefreshToken.Should().Be(refreshToken);

        // Verify a new session was added to the user
        var user = await UserRepository.GetWithAllDataAsync(1);
        user.Sessions.Should().Contain(s => s.RefreshToken == refreshToken);
    }

    [Fact]
    public async Task Handle_WithInvalidEmail_ShouldReturnFailure()
    {
        // Arrange
        var command = new LoginUserCommand
        {
            UsernameOrEmail = "nonexistent@example.com",
            Password = "password123"
        };

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Invalid username/email or password");
    }

    [Fact]
    public async Task Handle_WithInvalidUsername_ShouldReturnFailure()
    {
        // Arrange
        var command = new LoginUserCommand
        {
            UsernameOrEmail = "nonexistentuser",
            Password = "password123"
        };

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Invalid username/email or password");
    }

    [Fact]
    public async Task Handle_WithInvalidPassword_ShouldReturnFailure()
    {
        // Arrange
        var command = new LoginUserCommand
        {
            UsernameOrEmail = "test1@example.com",
            Password = "wrongpassword"
        };

        // Setup auth service mocks
        MockAuthService.Setup(x => x.VerifyPasswordAsync("wrongpassword", "password-hash-1"))
            .ReturnsAsync(false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Invalid username/email or password");

        // Verify no new session was added
        var user = await UserRepository.GetWithAllDataAsync(1);
        var initialSessionCount = 2; // From the seeded data
        user.Sessions.Should().HaveCount(initialSessionCount);
    }
}