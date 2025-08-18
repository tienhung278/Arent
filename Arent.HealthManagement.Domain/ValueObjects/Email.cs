using System.Text.RegularExpressions;
using Arent.HealthManagement.Domain.Exceptions;

namespace Arent.HealthManagement.Domain.ValueObjects;

public class Email : IEquatable<Email>
{
    private static readonly Regex EmailRegex = new(
        @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public Email(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("Email cannot be empty");

        if (!EmailRegex.IsMatch(value))
            throw new DomainException("Invalid email format");

        Value = value.ToLowerInvariant();
    }

    public string Value { get; }

    public bool Equals(Email? other)
    {
        return other is not null && Value == other.Value;
    }

    public static implicit operator string(Email email)
    {
        return email.Value;
    }

    public static explicit operator Email(string email)
    {
        return new Email(email);
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as Email);
    }

    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }

    public override string ToString()
    {
        return Value;
    }
}