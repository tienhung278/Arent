using Arent.HealthManagement.Domain.Exceptions;

namespace Arent.HealthManagement.Domain.ValueObjects;

public class CalorieAmount : IEquatable<CalorieAmount>
{
    public CalorieAmount(int value)
    {
        if (value < 0)
            throw new DomainException("Calories cannot be negative");

        if (value > 10000)
            throw new DomainException("Calories cannot exceed 10,000");

        Value = value;
    }

    public int Value { get; }
    public string Unit => "kcal";

    public bool Equals(CalorieAmount? other)
    {
        return other is not null && Value == other.Value;
    }

    public static implicit operator int(CalorieAmount calories)
    {
        return calories.Value;
    }

    public static explicit operator CalorieAmount(int calories)
    {
        return new CalorieAmount(calories);
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as CalorieAmount);
    }

    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }

    public override string ToString()
    {
        return $"{Value} {Unit}";
    }
}