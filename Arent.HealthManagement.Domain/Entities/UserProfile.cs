using Arent.HealthManagement.Domain.Common;
using Arent.HealthManagement.Domain.Enums;
using Arent.HealthManagement.Domain.ValueObjects;

namespace Arent.HealthManagement.Domain.Entities;

public class UserProfile : AuditableEntity
{
    private decimal? _heightCm;
    private decimal? _targetWeightKg;

    public int UserId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public Gender Gender { get; set; } = Gender.NotSpecified;

    public decimal? HeightCm
    {
        get => _heightCm;
        set
        {
            if (value.HasValue)
                _heightCm = new Height(value.Value).Value;
            else
                _heightCm = null;
        }
    }

    public decimal? TargetWeightKg
    {
        get => _targetWeightKg;
        set
        {
            if (value.HasValue)
                _targetWeightKg = new Weight(value.Value).Value;
            else
                _targetWeightKg = null;
        }
    }

    public ActivityLevel ActivityLevel { get; set; } = ActivityLevel.Sedentary;

    // Navigation property
    public User User { get; set; } = null!;

    public int? GetAge()
    {
        if (!DateOfBirth.HasValue) return null;

        var today = DateTime.Today;
        var age = today.Year - DateOfBirth.Value.Year;

        if (DateOfBirth.Value.Date > today.AddYears(-age))
            age--;

        return age;
    }

    public decimal? CalculateBMR()
    {
        if (!HeightCm.HasValue || !TargetWeightKg.HasValue || !DateOfBirth.HasValue)
            return null;

        var age = GetAge();
        if (!age.HasValue) return null;

        // Harris-Benedict Equation
        return Gender switch
        {
            Gender.Male => 88.362m + 13.397m * TargetWeightKg.Value + 4.799m * HeightCm.Value - 5.677m * age.Value,
            Gender.Female => 447.593m + 9.247m * TargetWeightKg.Value + 3.098m * HeightCm.Value - 4.330m * age.Value,
            _ => null
        };
    }
}