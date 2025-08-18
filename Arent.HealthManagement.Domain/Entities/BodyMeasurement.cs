using Arent.HealthManagement.Domain.Common;
using Arent.HealthManagement.Domain.Exceptions;
using Arent.HealthManagement.Domain.ValueObjects;

namespace Arent.HealthManagement.Domain.Entities;

public class BodyMeasurement : AuditableEntity
{
    private decimal? _bodyFatPercentage;
    private decimal? _muscleMassKg;
    private decimal? _weightKg;

    public int UserId { get; set; }
    public DateTime MeasurementDate { get; set; }

    public decimal? WeightKg
    {
        get => _weightKg;
        set
        {
            if (value.HasValue)
                _weightKg = new Weight(value.Value).Value;
            else
                _weightKg = null;
        }
    }

    public decimal? BodyFatPercentage
    {
        get => _bodyFatPercentage;
        set
        {
            if (value.HasValue)
            {
                if (value < 0 || value > 100)
                    throw new DomainException("Body fat percentage must be between 0 and 100");
                _bodyFatPercentage = Math.Round(value.Value, 2);
            }
            else
            {
                _bodyFatPercentage = null;
            }
        }
    }

    public decimal? MuscleMassKg
    {
        get => _muscleMassKg;
        set
        {
            if (value.HasValue)
                _muscleMassKg = new Weight(value.Value).Value;
            else
                _muscleMassKg = null;
        }
    }

    public decimal? Bmi { get; set; }
    public string? Notes { get; set; }

    // Navigation property
    public User User { get; set; } = null!;

    public decimal? CalculateBMI(decimal heightCm)
    {
        if (!WeightKg.HasValue || heightCm <= 0) return null;

        var heightM = heightCm / 100m;
        return Math.Round(WeightKg.Value / (heightM * heightM), 2);
    }

    public string GetBMICategory()
    {
        if (!Bmi.HasValue) return "Unknown";

        return Bmi.Value switch
        {
            < 18.5m => "Underweight",
            >= 18.5m and < 25m => "Normal weight",
            >= 25m and < 30m => "Overweight",
            >= 30m => "Obese"
        };
    }
}