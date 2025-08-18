using Arent.HealthManagement.Application.Tests.Common;
using Arent.HealthManagement.Application.UseCases.Users.Commands.RegisterUser;
using Arent.HealthManagement.Domain.Enums;
using FluentAssertions;
using Moq;

namespace Arent.HealthManagement.Application.Tests.UseCases.Users.Commands.RegisterUser;

public class RegisterUserCommandHandlerTests : TestBase
{
    private readonly RegisterUserCommandHandler _handler;

    public RegisterUserCommandHandlerTests()
    {
        _handler = new RegisterUserCommandHandler(
            UserRepository,
            MockAuthService.Object,
            UnitOfWork);
    }

    [Fact]
    public async Task Handle_WithValidCommand_ShouldCreateUserAndReturnId()
    {
        // Arrange
        var command = new RegisterUserCommand
        {
            Username = "newuser",
            Email = "newuser@example.com",
            Password = "Password123!",
            FirstName = "New",
            LastName = "User",
            DateOfBirth = new DateTime(1990, 1, 1),
            Gender = "Male",
            Height = 180
        };

        // Setup auth service mock
        var hashedPassword = "hashed-password";
        MockAuthService.Setup(x => x.HashPasswordAsync(command.Password))
            .ReturnsAsync(hashedPassword);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeGreaterThan(0);

        // Verify user was created in the database
        var user = await UserRepository.GetWithAllDataAsync(result.Value);
        user.Should().NotBeNull();
        user.Username.Should().Be(command.Username);
        user.Email.Should().Be(command.Email);
        user.PasswordHash.Should().Be(hashedPassword);

        // Verify profile was created
        user.Profile.Should().NotBeNull();
        user.Profile.FirstName.Should().Be(command.FirstName);
        user.Profile.LastName.Should().Be(command.LastName);
        user.Profile.DateOfBirth.Should().Be(command.DateOfBirth);
        user.Profile.Gender.Should().Be(Gender.Male);
        user.Profile.HeightCm.Should().Be((decimal)command.Height!);
    }

    [Fact]
    public async Task Handle_WithExistingUsername_ShouldReturnFailure()
    {
        // Arrange
        var command = new RegisterUserCommand
        {
            Username = "Test User 1", // Using existing username from seeded data
            Email = "newuser@example.com",
            Password = "Password123!",
            FirstName = "New",
            LastName = "User"
        };

        // Setup auth service mock
        MockAuthService.Setup(x => x.HashPasswordAsync(command.Password))
            .ReturnsAsync("hashed-password");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Username already exists");

        // Verify no new user was created
        var users = await UserRepository.GetAllAsync();
        users.Count().Should().Be(2); // Only the seeded users
    }

    [Fact]
    public async Task Handle_WithExistingEmail_ShouldReturnFailure()
    {
        // Arrange
        var command = new RegisterUserCommand
        {
            Username = "newuser",
            Email = "test1@example.com", // Using existing email
            Password = "Password123!",
            FirstName = "New",
            LastName = "User"
        };

        // Setup auth service mock
        MockAuthService.Setup(x => x.HashPasswordAsync(command.Password))
            .ReturnsAsync("hashed-password");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Email already exists");

        // Verify no new user was created
        var users = await UserRepository.GetAllAsync();
        users.Count().Should().Be(2); // Only the seeded users
    }

    [Fact]
    public async Task Handle_WithInvalidGender_ShouldSetGenderToNotSpecified()
    {
        // Arrange
        var command = new RegisterUserCommand
        {
            Username = "newuser",
            Email = "newuser@example.com",
            Password = "Password123!",
            FirstName = "New",
            LastName = "User",
            Gender = "InvalidGender" // Invalid gender value
        };

        // Setup auth service mock
        var hashedPassword = "hashed-password";
        MockAuthService.Setup(x => x.HashPasswordAsync(command.Password))
            .ReturnsAsync(hashedPassword);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeGreaterThan(0);

        // Verify user was created with NotSpecified gender
        var user = await UserRepository.GetWithAllDataAsync(result.Value);
        user.Profile.Gender.Should().Be(Gender.NotSpecified);
    }
}