using Arent.HealthManagement.Domain.Exceptions;

namespace Arent.HealthManagement.Domain.ValueObjects;

public class Height : IEquatable<Height>
{
    public Height(decimal value)
    {
        if (value <= 0)
            throw new DomainException("Height must be greater than zero");

        if (value < 50 || value > 300)
            throw new DomainException("Height must be between 50 and 300 cm");

        Value = Math.Round(value, 2);
    }

    public decimal Value { get; }
    public string Unit => "cm";

    public bool Equals(Height? other)
    {
        return other is not null && Value == other.Value;
    }

    public static implicit operator decimal(Height height)
    {
        return height.Value;
    }

    public static explicit operator Height(decimal height)
    {
        return new Height(height);
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as Height);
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