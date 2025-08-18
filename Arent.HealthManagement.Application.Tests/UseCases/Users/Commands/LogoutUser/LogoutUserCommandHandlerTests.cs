using Arent.HealthManagement.Application.Interfaces;
using Arent.HealthManagement.Application.Interfaces.Repositories;
using Arent.HealthManagement.Application.Tests.Common;
using Arent.HealthManagement.Application.UseCases.Users.Commands.LogoutUser;
using Arent.HealthManagement.Domain.Entities;
using Moq;

namespace Arent.HealthManagement.Application.Tests.UseCases.Users.Commands.LogoutUser;

public class LogoutUserCommandHandlerTests : TestBase
{
    private readonly LogoutUserCommandHandler _handler;
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly Mock<IUserRepository> _mockUserRepository;

    public LogoutUserCommandHandlerTests()
    {
        _mockUserRepository = new Mock<IUserRepository>();
        _mockUnitOfWork = new Mock<IUnitOfWork>();
        _handler = new LogoutUserCommandHandler(_mockUserRepository.Object, _mockUnitOfWork.Object);
    }

    [Fact]
    public async Task Handle_ValidRequest_ReturnsSuccess()
    {
        // Arrange
        var userId = 1;
        var refreshToken = "valid-refresh-token";
        var user = new User
        {
            Username = "testuser",
            Email = "test@example.com",
            Sessions = new List<UserSession>
            {
                new()
                {
                    UserId = userId,
                    RefreshToken = refreshToken,
                    ExpiresAt = DateTime.UtcNow.AddDays(7)
                }
            }
        };
        user.SetId(userId);
        user.Sessions.First().SetId(1);

        _mockUserRepository.Setup(r => r.GetWithAllDataAsync(userId))
            .ReturnsAsync(user);

        var command = new LogoutUserCommand
        {
            UserId = userId,
            RefreshToken = refreshToken
        };

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Value);
        _mockUserRepository.Verify(r => r.Update(It.IsAny<User>()), Times.Once);
        _mockUnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_UserNotFound_ReturnsFailure()
    {
        // Arrange
        var userId = 1;
        var refreshToken = "valid-refresh-token";

        _mockUserRepository.Setup(r => r.GetWithAllDataAsync(userId))
            .ReturnsAsync((User?)null);

        var command = new LogoutUserCommand
        {
            UserId = userId,
            RefreshToken = refreshToken
        };

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("User not found", result.Error);
        _mockUserRepository.Verify(r => r.Update(It.IsAny<User>()), Times.Never);
        _mockUnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_SessionNotFound_ReturnsFailure()
    {
        // Arrange
        var userId = 1;
        var refreshToken = "invalid-refresh-token";
        var user = new User
        {
            Username = "testuser",
            Email = "test@example.com",
            Sessions = new List<UserSession>
            {
                new()
                {
                    UserId = userId,
                    RefreshToken = "different-refresh-token",
                    ExpiresAt = DateTime.UtcNow.AddDays(7)
                }
            }
        };
        user.SetId(userId);
        user.Sessions.First().SetId(1);

        _mockUserRepository.Setup(r => r.GetWithAllDataAsync(userId))
            .ReturnsAsync(user);

        var command = new LogoutUserCommand
        {
            UserId = userId,
            RefreshToken = refreshToken
        };

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Session not found", result.Error);
        _mockUserRepository.Verify(r => r.Update(It.IsAny<User>()), Times.Never);
        _mockUnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}