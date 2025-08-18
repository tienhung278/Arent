using Arent.HealthManagement.Application.Interfaces.Repositories;
using Arent.HealthManagement.Domain.Entities;
using Arent.HealthManagement.Infrastructure.Persistence.Repositories;
using AutoMapper;
using Moq;

namespace Arent.HealthManagement.Application.Tests.Common;

public abstract class MealsTestBase : TestBase
{
    protected readonly IMealCategoryRepository MealCategoryRepository;
    protected readonly IMealRepository MealRepository;
    protected readonly Mock<IMapper> MockMapper;

    protected MealsTestBase()
    {
        // Create and register repositories
        MealRepository = new MealRepository(DbContext);
        MealCategoryRepository = new MealCategoryRepository(DbContext);

        // Create mock mapper
        MockMapper = new Mock<IMapper>();

        // Seed test data
        SeedMealCategories();
        SeedMeals();
    }

    private void SeedMealCategories()
    {
        // Create meal categories
        var categories = new List<MealCategory>
        {
            new() { Name = "breakfast", DisplayOrder = 1 },
            new() { Name = "lunch", DisplayOrder = 2 },
            new() { Name = "dinner", DisplayOrder = 3 },
            new() { Name = "snack", DisplayOrder = 4 }
        };

        // Add categories to database
        DbContext.Set<MealCategory>().AddRange(categories);
        DbContext.SaveChanges();
    }

    private void SeedMeals()
    {
        // Get the categories from the database
        var breakfastCategory = DbContext.Set<MealCategory>().First(c => c.Name == "breakfast");
        var lunchCategory = DbContext.Set<MealCategory>().First(c => c.Name == "lunch");
        var dinnerCategory = DbContext.Set<MealCategory>().First(c => c.Name == "dinner");
        var snackCategory = DbContext.Set<MealCategory>().First(c => c.Name == "snack");

        // Create test meals for user 1
        var user1Meals = new List<Meal>
        {
            new()
            {
                UserId = 1,
                MealDate = DateTime.UtcNow.Date.AddDays(-2).AddHours(8), // Breakfast 2 days ago
                CategoryId = breakfastCategory.Id,
                MealName = "Oatmeal with berries",
                Calories = 350,
                ProteinG = 12.5m,
                CarbsG = 45.2m,
                FatG = 9.8m,
                FiberG = 6.5m,
                Notes = "Added honey"
            },
            new()
            {
                UserId = 1,
                MealDate = DateTime.UtcNow.Date.AddDays(-2).AddHours(13), // Lunch 2 days ago
                CategoryId = lunchCategory.Id,
                MealName = "Chicken salad",
                Calories = 450,
                ProteinG = 35.0m,
                CarbsG = 25.0m,
                FatG = 15.5m,
                FiberG = 4.2m,
                Notes = "With olive oil dressing"
            },
            new()
            {
                UserId = 1,
                MealDate = DateTime.UtcNow.Date.AddDays(-1).AddHours(8), // Breakfast yesterday
                CategoryId = breakfastCategory.Id,
                MealName = "Scrambled eggs with toast",
                Calories = 380,
                ProteinG = 18.0m,
                CarbsG = 30.0m,
                FatG = 12.0m,
                FiberG = 2.0m,
                Notes = "Used whole grain bread"
            },
            new()
            {
                UserId = 1,
                MealDate = DateTime.UtcNow.Date.AddHours(8), // Breakfast today
                CategoryId = breakfastCategory.Id,
                MealName = "Protein smoothie",
                Calories = 320,
                ProteinG = 25.0m,
                CarbsG = 35.0m,
                FatG = 8.0m,
                FiberG = 5.0m,
                Notes = "With banana and spinach"
            }
        };

        // Create test meals for user 2
        var user2Meals = new List<Meal>
        {
            new()
            {
                UserId = 2,
                MealDate = DateTime.UtcNow.Date.AddDays(-1).AddHours(19), // Dinner yesterday
                CategoryId = dinnerCategory.Id,
                MealName = "Grilled salmon with vegetables",
                Calories = 520,
                ProteinG = 40.0m,
                CarbsG = 20.0m,
                FatG = 25.0m,
                FiberG = 8.0m,
                Notes = "With steamed broccoli and carrots"
            },
            new()
            {
                UserId = 2,
                MealDate = DateTime.UtcNow.Date.AddHours(12), // Lunch today
                CategoryId = lunchCategory.Id,
                MealName = "Vegetable soup with bread",
                Calories = 380,
                ProteinG = 15.0m,
                CarbsG = 50.0m,
                FatG = 10.0m,
                FiberG = 12.0m,
                Notes = "Homemade soup"
            }
        };

        // Add all meals to database
        DbContext.Set<Meal>().AddRange(user1Meals);
        DbContext.Set<Meal>().AddRange(user2Meals);
        DbContext.SaveChanges();
    }
}