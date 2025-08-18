using Arent.HealthManagement.Domain.Exceptions;
using FluentAssertions;

namespace Arent.HealthManagement.Domain.Tests.Exeptions;

public class DomainExceptionTests
{
    [Fact]
    public void Constructor_WithMessage_ShouldSetMessage()
    {
        // Arrange
        const string errorMessage = "Test domain error";

        // Act
        var exception = new DomainException(errorMessage);

        // Assert
        exception.Message.Should().Be(errorMessage);
    }

    [Fact]
    public void Constructor_WithMessageAndInnerException_ShouldSetBoth()
    {
        // Arrange
        const string errorMessage = "Test domain error";
        var innerException = new InvalidOperationException("Inner exception");

        // Act
        var exception = new DomainException(errorMessage, innerException);

        // Assert
        exception.Message.Should().Be(errorMessage);
        exception.InnerException.Should().BeSameAs(innerException);
    }

    [Fact]
    public void DomainException_ShouldInheritFromException()
    {
        // Arrange & Act
        var exception = new DomainException("Test");

        // Assert
        exception.Should().BeAssignableTo<Exception>();
    }
}