using Arent.HealthManagement.Domain.Exceptions;
using Arent.HealthManagement.Domain.ValueObjects;
using FluentAssertions;

namespace Arent.HealthManagement.Domain.Tests.ValueObjects;

public class HeightTests
{
    [Theory]
    [InlineData(170.5)]
    [InlineData(50)]
    [InlineData(300)]
    public void Constructor_WithValidHeight_ShouldCreateInstance(decimal validHeight)
    {
        // Act
        var height = new Height(validHeight);

        // Assert
        height.Value.Should().Be(validHeight);
        height.Unit.Should().Be("cm");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Constructor_WithZeroOrNegativeHeight_ShouldThrowDomainException(decimal invalidHeight)
    {
        // Act & Assert
        var action = () => new Height(invalidHeight);
        action.Should().Throw<DomainException>()
            .WithMessage("Height must be greater than zero");
    }

    [Theory]
    [InlineData(49.99)]
    [InlineData(300.01)]
    [InlineData(400)]
    [InlineData(10)]
    public void Constructor_WithHeightOutOfRange_ShouldThrowDomainException(decimal outOfRangeHeight)
    {
        // Act & Assert
        var action = () => new Height(outOfRangeHeight);
        action.Should().Throw<DomainException>()
            .WithMessage("Height must be between 50 and 300 cm");
    }

    [Fact]
    public void Constructor_ShouldRoundToTwoDecimalPlaces()
    {
        // Arrange
        var preciseHeight = 170.555m;

        // Act
        var height = new Height(preciseHeight);

        // Assert
        height.Value.Should().Be(170.56m);
    }

    [Fact]
    public void ImplicitConversion_FromHeightToDecimal_ShouldReturnValue()
    {
        // Arrange
        var height = new Height(170.5m);

        // Act
        decimal value = height;

        // Assert
        value.Should().Be(170.5m);
    }

    [Fact]
    public void ExplicitConversion_FromDecimalToHeight_ShouldCreateInstance()
    {
        // Arrange
        var validHeight = 170.5m;

        // Act
        var height = (Height)validHeight;

        // Assert
        height.Value.Should().Be(validHeight);
    }

    [Fact]
    public void Equals_WithSameValue_ShouldReturnTrue()
    {
        // Arrange
        var height1 = new Height(170.5m);
        var height2 = new Height(170.5m);

        // Act & Assert
        height1.Equals(height2).Should().BeTrue();
    }

    [Fact]
    public void Equals_WithDifferentValue_ShouldReturnFalse()
    {
        // Arrange
        var height1 = new Height(170.5m);
        var height2 = new Height(180.5m);

        // Act & Assert
        height1.Equals(height2).Should().BeFalse();
    }

    [Fact]
    public void Equals_WithNull_ShouldReturnFalse()
    {
        // Arrange
        var height = new Height(170.5m);

        // Act & Assert
        height.Equals(null).Should().BeFalse();
    }

    [Fact]
    public void GetHashCode_WithSameValue_ShouldReturnSameHashCode()
    {
        // Arrange
        var height1 = new Height(170.5m);
        var height2 = new Height(170.5m);

        // Act & Assert
        height1.GetHashCode().Should().Be(height2.GetHashCode());
    }

    [Fact]
    public void ToString_ShouldReturnValueWithUnit()
    {
        // Arrange
        var height = new Height(170.5m);

        // Act
        var result = height.ToString();

        // Assert
        result.Should().Be("170.5 cm");
    }
}