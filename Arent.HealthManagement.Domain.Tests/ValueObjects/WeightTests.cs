using Arent.HealthManagement.Domain.Exceptions;
using Arent.HealthManagement.Domain.ValueObjects;
using FluentAssertions;

namespace Arent.HealthManagement.Domain.Tests.ValueObjects;

public class WeightTests
{
    [Theory]
    [InlineData(70.5)]
    [InlineData(0.01)]
    [InlineData(999.99)]
    public void Constructor_WithValidWeight_ShouldCreateInstance(decimal validWeight)
    {
        // Act
        var weight = new Weight(validWeight);

        // Assert
        weight.Value.Should().Be(validWeight);
        weight.Unit.Should().Be("kg");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Constructor_WithZeroOrNegativeWeight_ShouldThrowDomainException(decimal invalidWeight)
    {
        // Act & Assert
        var action = () => new Weight(invalidWeight);
        action.Should().Throw<DomainException>()
            .WithMessage("Weight must be greater than zero");
    }

    [Theory]
    [InlineData(1000)]
    [InlineData(1500)]
    public void Constructor_WithExcessiveWeight_ShouldThrowDomainException(decimal excessiveWeight)
    {
        // Act & Assert
        var action = () => new Weight(excessiveWeight);
        action.Should().Throw<DomainException>()
            .WithMessage("Weight cannot exceed 999.99 kg");
    }

    [Fact]
    public void Constructor_ShouldRoundToTwoDecimalPlaces()
    {
        // Arrange
        var preciseWeight = 70.555m;

        // Act
        var weight = new Weight(preciseWeight);

        // Assert
        weight.Value.Should().Be(70.56m);
    }

    [Fact]
    public void ImplicitConversion_FromWeightToDecimal_ShouldReturnValue()
    {
        // Arrange
        var weight = new Weight(70.5m);

        // Act
        decimal value = weight;

        // Assert
        value.Should().Be(70.5m);
    }

    [Fact]
    public void ExplicitConversion_FromDecimalToWeight_ShouldCreateInstance()
    {
        // Arrange
        var validWeight = 70.5m;

        // Act
        var weight = (Weight)validWeight;

        // Assert
        weight.Value.Should().Be(validWeight);
    }

    [Fact]
    public void Equals_WithSameValue_ShouldReturnTrue()
    {
        // Arrange
        var weight1 = new Weight(70.5m);
        var weight2 = new Weight(70.5m);

        // Act & Assert
        weight1.Equals(weight2).Should().BeTrue();
    }

    [Fact]
    public void Equals_WithDifferentValue_ShouldReturnFalse()
    {
        // Arrange
        var weight1 = new Weight(70.5m);
        var weight2 = new Weight(80.5m);

        // Act & Assert
        weight1.Equals(weight2).Should().BeFalse();
    }

    [Fact]
    public void Equals_WithNull_ShouldReturnFalse()
    {
        // Arrange
        var weight = new Weight(70.5m);

        // Act & Assert
        weight.Equals(null).Should().BeFalse();
    }

    [Fact]
    public void GetHashCode_WithSameValue_ShouldReturnSameHashCode()
    {
        // Arrange
        var weight1 = new Weight(70.5m);
        var weight2 = new Weight(70.5m);

        // Act & Assert
        weight1.GetHashCode().Should().Be(weight2.GetHashCode());
    }

    [Fact]
    public void ToString_ShouldReturnValueWithUnit()
    {
        // Arrange
        var weight = new Weight(70.5m);

        // Act
        var result = weight.ToString();

        // Assert
        result.Should().Be("70.5 kg");
    }
}