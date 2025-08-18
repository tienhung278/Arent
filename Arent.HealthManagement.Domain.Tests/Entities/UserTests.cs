using Arent.HealthManagement.Domain.Common;
using Arent.HealthManagement.Domain.Entities;
using Arent.HealthManagement.Domain.Exceptions;
using FluentAssertions;

namespace Arent.HealthManagement.Domain.Tests.Entities;

public class UserTests
{
    [Fact]
    public void User_ShouldInheritFromAuditableEntity()
    {
        // Arrange & Act
        var user = new User();

        // Assert
        user.Should().BeAssignableTo<AuditableEntity>();
    }

    [Fact]
    public void Email_WhenSetWithValidValue_ShouldSetProperty()
    {
        // Arrange
        var user = new User();
        const string validEmail = "test@example.com";

        // Act
        user.Email = validEmail;

        // Assert
        user.Email.Should().Be(validEmail);
    }

    [Theory]
    [InlineData("")]
    [InlineData("invalid-email")]
    [InlineData("invalid@")]
    [InlineData("@example.com")]
    public void Email_WhenSetWithInvalidValue_ShouldThrowDomainException(string invalidEmail)
    {
        // Arrange
        var user = new User();

        // Act & Assert
        var action = () => user.Email = invalidEmail;
        action.Should().Throw<DomainException>();
    }

    [Fact]
    public void Username_WhenSetWithValidValue_ShouldSetProperty()
    {
        // Arrange
        var user = new User();
        const string validUsername = "testuser";

        // Act
        user.Username = validUsername;

        // Assert
        user.Username.Should().Be(validUsername);
    }

    [Theory]
    [InlineData("ab")]
    [InlineData("a")]
    public void Username_WhenTooShort_ShouldThrowDomainException(string shortUsername)
    {
        // Arrange
        var user = new User();

        // Act & Assert
        var action = () => user.Username = shortUsername;
        action.Should().Throw<DomainException>()
            .WithMessage("*at least 3 characters*");
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Username_WhenEmptyOrWhitespace_ShouldThrowDomainException(string emptyUsername)
    {
        // Arrange
        var user = new User();

        // Act & Assert
        var action = () => user.Username = emptyUsername;
        action.Should().Throw<DomainException>()
            .WithMessage("Username cannot be empty");
    }

    [Fact]
    public void Username_WhenTooLong_ShouldThrowDomainException()
    {
        // Arrange
        var user = new User();
        var longUsername = new string('a', 51);

        // Act & Assert
        var action = () => user.Username = longUsername;
        action.Should().Throw<DomainException>()
            .WithMessage("*cannot exceed 50 characters*");
    }

    [Fact]
    public void SetPassword_WithValidHash_ShouldSetPasswordHash()
    {
        // Arrange
        var user = new User();
        const string validHash = "hashedpassword123";

        // Act
        user.SetPassword(validHash);

        // Assert
        user.PasswordHash.Should().Be(validHash);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void SetPassword_WithInvalidHash_ShouldThrowDomainException(string? invalidHash)
    {
        // Arrange
        var user = new User();

        // Act & Assert
        var action = () => user.SetPassword(invalidHash!);
        action.Should().Throw<DomainException>()
            .WithMessage("Password hash cannot be empty");
    }

    [Fact]
    public void EmailVerified_DefaultValue_ShouldBeFalse()
    {
        // Arrange & Act
        var user = new User();

        // Assert
        user.EmailVerified.Should().BeFalse();
    }

    [Fact]
    public void EmailVerifiedAt_DefaultValue_ShouldBeNull()
    {
        // Arrange & Act
        var user = new User();

        // Assert
        user.EmailVerifiedAt.Should().BeNull();
    }

    [Fact]
    public void NavigationProperties_ShouldBeInitialized()
    {
        // Arrange & Act
        var user = new User();

        // Assert
        user.BodyMeasurements.Should().NotBeNull().And.BeEmpty();
        user.Meals.Should().NotBeNull().And.BeEmpty();
        user.Exercises.Should().NotBeNull().And.BeEmpty();
        user.DailyAchievements.Should().NotBeNull().And.BeEmpty();
        user.DiaryEntries.Should().NotBeNull().And.BeEmpty();
        user.Sessions.Should().NotBeNull().And.BeEmpty();
        user.ArticleFavorites.Should().NotBeNull().And.BeEmpty();
        user.Profile.Should().BeNull();
    }
}