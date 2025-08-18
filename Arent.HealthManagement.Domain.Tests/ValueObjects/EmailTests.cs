using Arent.HealthManagement.Domain.Exceptions;
using Arent.HealthManagement.Domain.ValueObjects;
using FluentAssertions;

namespace Arent.HealthManagement.Domain.Tests.ValueObjects;

public class EmailTests
{
    [Theory]
    [InlineData("test@example.com")]
    [InlineData("user.name@domain.co.uk")]
    [InlineData("first.last@subdomain.example.org")]
    [InlineData("email123@domain456.com")]
    public void Constructor_WithValidEmail_ShouldCreateInstance(string validEmail)
    {
        // Act
        var email = new Email(validEmail);

        // Assert
        email.Value.Should().Be(validEmail.ToLowerInvariant());
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Constructor_WithEmptyEmail_ShouldThrowDomainException(string? emptyEmail)
    {
        // Act & Assert
        var action = () => new Email(emptyEmail!);
        action.Should().Throw<DomainException>()
            .WithMessage("Email cannot be empty");
    }

    [Theory]
    [InlineData("invalid")]
    [InlineData("invalid@")]
    [InlineData("@example.com")]
    [InlineData("user@.com")]
    [InlineData("user@domain")]
    public void Constructor_WithInvalidFormat_ShouldThrowDomainException(string invalidEmail)
    {
        // Act & Assert
        var action = () => new Email(invalidEmail);
        action.Should().Throw<DomainException>()
            .WithMessage("Invalid email format");
    }

    [Fact]
    public void ImplicitConversion_FromEmailToString_ShouldReturnValue()
    {
        // Arrange
        var email = new Email("test@example.com");

        // Act
        string value = email;

        // Assert
        value.Should().Be("test@example.com");
    }

    [Fact]
    public void ExplicitConversion_FromStringToEmail_ShouldCreateInstance()
    {
        // Arrange
        const string validEmail = "test@example.com";

        // Act
        var email = (Email)validEmail;

        // Assert
        email.Value.Should().Be(validEmail);
    }

    [Fact]
    public void Equals_WithSameValue_ShouldReturnTrue()
    {
        // Arrange
        var email1 = new Email("test@example.com");
        var email2 = new Email("test@example.com");

        // Act & Assert
        email1.Equals(email2).Should().BeTrue();
        (email1 == email2).Should().BeFalse(); // Reference equality, not overloaded
    }

    [Fact]
    public void Equals_WithDifferentValue_ShouldReturnFalse()
    {
        // Arrange
        var email1 = new Email("test1@example.com");
        var email2 = new Email("test2@example.com");

        // Act & Assert
        email1.Equals(email2).Should().BeFalse();
    }

    [Fact]
    public void Equals_WithNull_ShouldReturnFalse()
    {
        // Arrange
        var email = new Email("test@example.com");

        // Act & Assert
        email.Equals(null).Should().BeFalse();
    }

    [Fact]
    public void GetHashCode_WithSameValue_ShouldReturnSameHashCode()
    {
        // Arrange
        var email1 = new Email("test@example.com");
        var email2 = new Email("test@example.com");

        // Act & Assert
        email1.GetHashCode().Should().Be(email2.GetHashCode());
    }

    [Fact]
    public void ToString_ShouldReturnValue()
    {
        // Arrange
        var email = new Email("test@example.com");

        // Act
        var result = email.ToString();

        // Assert
        result.Should().Be("test@example.com");
    }

    [Fact]
    public void Constructor_ShouldNormalizeToLowercase()
    {
        // Arrange
        const string mixedCaseEmail = "Test.User@Example.COM";

        // Act
        var email = new Email(mixedCaseEmail);

        // Assert
        email.Value.Should().Be("test.user@example.com");
    }
}