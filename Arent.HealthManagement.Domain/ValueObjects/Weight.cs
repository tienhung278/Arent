using Arent.HealthManagement.Domain.Exceptions;

namespace Arent.HealthManagement.Domain.ValueObjects;

public class Weight : IEquatable<Weight>
{
    public Weight(decimal value)
    {
        if (value <= 0)
            throw new DomainException("Weight must be greater than zero");

        if (value > 999.99m)
            throw new DomainException("Weight cannot exceed 999.99 kg");

        Value = Math.Round(value, 2);
    }

    public decimal Value { get; }
    public string Unit => "kg";

    public bool Equals(Weight? other)
    {
        return other is not null && Value == other.Value;
    }

    public static implicit operator decimal(Weight weight)
    {
        return weight.Value;
    }

    public static explicit operator Weight(decimal weight)
    {
        return new Weight(weight);
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as Weight);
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