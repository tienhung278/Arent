using Arent.HealthManagement.Domain.Common;
using Arent.HealthManagement.Domain.Exceptions;
using Arent.HealthManagement.Domain.ValueObjects;

namespace Arent.HealthManagement.Domain.Entities;

public class Exercise : AuditableEntity
{
    private int? _caloriesBurned;
    private int _durationMinutes;

    public int UserId { get; set; }
    public DateTime ExerciseDate { get; set; }
    public int CategoryId { get; set; }

    public int DurationMinutes
    {
        get => _durationMinutes;
        set
        {
            if (value <= 0)
                throw new DomainException("Exercise duration must be greater than zero");
            if (value > 1440) // 24 hours
                throw new DomainException("Exercise duration cannot exceed 24 hours");
            _durationMinutes = value;
        }
    }

    public int? CaloriesBurned
    {
        get => _caloriesBurned;
        set
        {
            if (value.HasValue)
                _caloriesBurned = new CalorieAmount(value.Value).Value;
            else
                _caloriesBurned = null;
        }
    }

    public string? Notes { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
    public ExerciseCategory Category { get; set; } = null!;

    public int CalculateEstimatedCalories()
    {
        return (int)Math.Round(Category.CaloriesPerMinute * DurationMinutes);
    }
}