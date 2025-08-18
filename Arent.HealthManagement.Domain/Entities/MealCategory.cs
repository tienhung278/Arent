using Arent.HealthManagement.Domain.Common;
using Arent.HealthManagement.Domain.Enums;

namespace Arent.HealthManagement.Domain.Entities;

public class MealCategory : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }

    // Navigation properties
    public ICollection<Meal> Meals { get; set; } = new List<Meal>();

    public MealType GetMealType()
    {
        return Name.ToLower() switch
        {
            "morning" => MealType.Morning,
            "lunch" => MealType.Lunch,
            "dinner" => MealType.Dinner,
            "snack" => MealType.Snack,
            _ => MealType.Snack
        };
    }
}