using Arent.HealthManagement.Domain.Common;
using Arent.HealthManagement.Domain.Exceptions;
using Arent.HealthManagement.Domain.ValueObjects;

namespace Arent.HealthManagement.Domain.Entities;

public class Meal : AuditableEntity
{
    private int? _calories;

    public int UserId { get; set; }
    public DateTime MealDate { get; set; }
    public int CategoryId { get; set; }
    public string? MealName { get; set; }

    public int? Calories
    {
        get => _calories;
        set
        {
            if (value.HasValue)
                _calories = new CalorieAmount(value.Value).Value;
            else
                _calories = null;
        }
    }

    public decimal? ProteinG { get; set; }
    public decimal? CarbsG { get; set; }
    public decimal? FatG { get; set; }
    public decimal? FiberG { get; set; }
    public string? ImageUrl { get; set; }
    public string? Notes { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
    public MealCategory Category { get; set; } = null!;

    public void ValidateNutritionValues()
    {
        if (ProteinG < 0 || CarbsG < 0 || FatG < 0 || FiberG < 0)
            throw new DomainException("Nutrition values cannot be negative");

        if (ProteinG > 1000 || CarbsG > 1000 || FatG > 1000 || FiberG > 200)
            throw new DomainException("Nutrition values exceed reasonable limits");
    }

    public int? CalculateEstimatedCalories()
    {
        if (!ProteinG.HasValue || !CarbsG.HasValue || !FatG.HasValue)
            return null;

        // 4 cal/g for protein and carbs, 9 cal/g for fat
        var estimatedCalories = ProteinG.Value * 4 + CarbsG.Value * 4 + FatG.Value * 9;
        return (int)Math.Round(estimatedCalories);
    }
}