using Arent.HealthManagement.Domain.Common;
using Arent.HealthManagement.Domain.ValueObjects;

namespace Arent.HealthManagement.Domain.Entities;

public class DailyAchievement : AuditableEntity
{
    private int _burnedCalories;
    private int _consumedCalories;
    private int _targetCalories;

    public int UserId { get; set; }
    public DateTime AchievementDate { get; set; }

    public int TargetCalories
    {
        get => _targetCalories;
        set => _targetCalories = new CalorieAmount(value).Value;
    }

    public int ConsumedCalories
    {
        get => _consumedCalories;
        set => _consumedCalories = new CalorieAmount(value).Value;
    }

    public int BurnedCalories
    {
        get => _burnedCalories;
        set => _burnedCalories = new CalorieAmount(value).Value;
    }

    public decimal? AchievementRate { get; set; }
    public int MealsLogged { get; set; }
    public int ExercisesLogged { get; set; }
    public bool WeightLogged { get; set; }

    // Navigation property
    public User User { get; set; } = null!;

    public decimal CalculateAchievementRate()
    {
        if (TargetCalories == 0) return 0m;

        var rate = (decimal)ConsumedCalories / TargetCalories * 100m;
        return Math.Min(100m, Math.Max(0m, Math.Round(rate, 2)));
    }

    public int GetNetCalories()
    {
        return ConsumedCalories - BurnedCalories;
    }

    public string GetAchievementLevel()
    {
        var rate = AchievementRate ?? CalculateAchievementRate();

        return rate switch
        {
            >= 90m => "Excellent",
            >= 75m => "Good",
            >= 50m => "Fair",
            >= 25m => "Poor",
            _ => "Very Poor"
        };
    }
}