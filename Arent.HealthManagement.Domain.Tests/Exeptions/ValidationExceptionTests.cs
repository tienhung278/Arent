using Arent.HealthManagement.Domain.Exceptions;
using FluentAssertions;

namespace Arent.HealthManagement.Domain.Tests.Exeptions;

public class ValidationExceptionTests
{
    [Fact]
    public void Constructor_WithSingleError_ShouldSetMessageAndErrors()
    {
        // Arrange
        const string errorMessage = "Test validation error";

        // Act
        var exception = new ValidationException(errorMessage);

        // Assert
        exception.Message.Should().Be(errorMessage);
        exception.Errors.Should().ContainSingle().Which.Should().Be(errorMessage);
    }

    [Fact]
    public void Constructor_WithMultipleErrors_ShouldSetDefaultMessageAndErrors()
    {
        // Arrange
        var errors = new List<string>
        {
            "First error",
            "Second error",
            "Third error"
        };

        // Act
        var exception = new ValidationException(errors);

        // Assert
        exception.Message.Should().Be("Validation failed");
        exception.Errors.Should().HaveCount(3);
        exception.Errors.Should().BeEquivalentTo(errors);
    }

    [Fact]
    public void Constructor_WithEmptyErrorsList_ShouldCreateEmptyErrorsList()
    {
        // Arrange
        var errors = new List<string>();

        // Act
        var exception = new ValidationException(errors);

        // Assert
        exception.Errors.Should().BeEmpty();
    }

    [Fact]
    public void ValidationException_ShouldInheritFromException()
    {
        // Arrange & Act
        var exception = new ValidationException("Test");

        // Assert
        exception.Should().BeAssignableTo<Exception>();
    }

    [Fact]
    public void Errors_ShouldBeReadOnly()
    {
        // Arrange
        var errors = new List<string> { "Error 1", "Error 2" };
        var exception = new ValidationException(errors);

        // Act & Assert
        exception.Errors.Should().BeAssignableTo<IReadOnlyList<string>>();

        // Verify that the original list modifications don't affect the exception's Errors
        errors.Add("Error 3");
        exception.Errors.Should().HaveCount(2);
    }
}