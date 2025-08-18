using Arent.HealthManagement.Domain.Exceptions;
using Arent.HealthManagement.Domain.ValueObjects;
using FluentAssertions;

namespace Arent.HealthManagement.Domain.Tests.ValueObjects;

public class CalorieAmountTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(500)]
    [InlineData(2000)]
    [InlineData(10000)]
    public void Constructor_WithValidCalories_ShouldCreateInstance(int validCalories)
    {
        // Act
        var calories = new CalorieAmount(validCalories);

        // Assert
        calories.Value.Should().Be(validCalories);
        calories.Unit.Should().Be("kcal");
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-100)]
    [InlineData(-5000)]
    public void Constructor_WithNegativeCalories_ShouldThrowDomainException(int negativeCalories)
    {
        // Act & Assert
        var action = () => new CalorieAmount(negativeCalories);
        action.Should().Throw<DomainException>()
            .WithMessage("Calories cannot be negative");
    }

    [Theory]
    [InlineData(10001)]
    [InlineData(15000)]
    [InlineData(20000)]
    public void Constructor_WithExcessiveCalories_ShouldThrowDomainException(int excessiveCalories)
    {
        // Act & Assert
        var action = () => new CalorieAmount(excessiveCalories);
        action.Should().Throw<DomainException>()
            .WithMessage("Calories cannot exceed 10,000");
    }

    [Fact]
    public void ImplicitConversion_FromCalorieAmountToInt_ShouldReturnValue()
    {
        // Arrange
        var calories = new CalorieAmount(2000);

        // Act
        int value = calories;

        // Assert
        value.Should().Be(2000);
    }

    [Fact]
    public void ExplicitConversion_FromIntToCalorieAmount_ShouldCreateInstance()
    {
        // Arrange
        var validCalories = 2000;

        // Act
        var calories = (CalorieAmount)validCalories;

        // Assert
        calories.Value.Should().Be(validCalories);
    }

    [Fact]
    public void Equals_WithSameValue_ShouldReturnTrue()
    {
        // Arrange
        var calories1 = new CalorieAmount(2000);
        var calories2 = new CalorieAmount(2000);

        // Act & Assert
        calories1.Equals(calories2).Should().BeTrue();
    }

    [Fact]
    public void Equals_WithDifferentValue_ShouldReturnFalse()
    {
        // Arrange
        var calories1 = new CalorieAmount(2000);
        var calories2 = new CalorieAmount(3000);

        // Act & Assert
        calories1.Equals(calories2).Should().BeFalse();
    }

    [Fact]
    public void Equals_WithNull_ShouldReturnFalse()
    {
        // Arrange
        var calories = new CalorieAmount(2000);

        // Act & Assert
        calories.Equals(null).Should().BeFalse();
    }

    [Fact]
    public void GetHashCode_WithSameValue_ShouldReturnSameHashCode()
    {
        // Arrange
        var calories1 = new CalorieAmount(2000);
        var calories2 = new CalorieAmount(2000);

        // Act & Assert
        calories1.GetHashCode().Should().Be(calories2.GetHashCode());
    }

    [Fact]
    public void ToString_ShouldReturnValueWithUnit()
    {
        // Arrange
        var calories = new CalorieAmount(2000);

        // Act
        var result = calories.ToString();

        // Assert
        result.Should().Be("2000 kcal");
    }
}