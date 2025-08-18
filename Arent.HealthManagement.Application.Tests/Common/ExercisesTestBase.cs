using Arent.HealthManagement.Application.Interfaces.Repositories;
using Arent.HealthManagement.Domain.Entities;
using Arent.HealthManagement.Infrastructure.Persistence.Repositories;
using AutoMapper;
using Moq;

namespace Arent.HealthManagement.Application.Tests.Common;

public abstract class ExercisesTestBase : TestBase
{
    protected readonly IExerciseRepository ExerciseRepository;
    protected readonly Mock<IMapper> MockMapper;

    protected ExercisesTestBase()
    {
        // Create and register repositories
        ExerciseRepository = new ExerciseRepository(DbContext);

        // Create mock mapper
        MockMapper = new Mock<IMapper>();

        // Seed test data
        SeedExerciseCategories();
        SeedExercises();
    }

    private void SeedExerciseCategories()
    {
        // Create exercise categories
        var categories = new List<ExerciseCategory>
        {
            new() { Name = "Running", CaloriesPerMinute = 10.0m },
            new() { Name = "Cycling", CaloriesPerMinute = 8.0m },
            new() { Name = "Swimming", CaloriesPerMinute = 9.0m },
            new() { Name = "Weight Training", CaloriesPerMinute = 6.0m },
            new() { Name = "Yoga", CaloriesPerMinute = 4.0m }
        };

        // Add categories to database
        DbContext.Set<ExerciseCategory>().AddRange(categories);
        DbContext.SaveChanges();
    }

    private void SeedExercises()
    {
        // Get the categories from the database
        var runningCategory = DbContext.Set<ExerciseCategory>().First(c => c.Name == "Running");
        var cyclingCategory = DbContext.Set<ExerciseCategory>().First(c => c.Name == "Cycling");
        var swimmingCategory = DbContext.Set<ExerciseCategory>().First(c => c.Name == "Swimming");
        var weightTrainingCategory = DbContext.Set<ExerciseCategory>().First(c => c.Name == "Weight Training");
        var yogaCategory = DbContext.Set<ExerciseCategory>().First(c => c.Name == "Yoga");

        // Create test exercises for user 1
        var user1Exercises = new List<Exercise>
        {
            new()
            {
                UserId = 1,
                ExerciseDate = DateTime.UtcNow.Date.AddDays(-2), // 2 days ago
                CategoryId = runningCategory.Id,
                DurationMinutes = 30,
                CaloriesBurned = 300,
                Notes = "Morning run"
            },
            new()
            {
                UserId = 1,
                ExerciseDate = DateTime.UtcNow.Date.AddDays(-1), // Yesterday
                CategoryId = weightTrainingCategory.Id,
                DurationMinutes = 45,
                CaloriesBurned = 270,
                Notes = "Upper body workout"
            },
            new()
            {
                UserId = 1,
                ExerciseDate = DateTime.UtcNow.Date, // Today
                CategoryId = yogaCategory.Id,
                DurationMinutes = 60,
                CaloriesBurned = 240,
                Notes = "Morning yoga session"
            }
        };

        // Create test exercises for user 2
        var user2Exercises = new List<Exercise>
        {
            new()
            {
                UserId = 2,
                ExerciseDate = DateTime.UtcNow.Date.AddDays(-1), // Yesterday
                CategoryId = cyclingCategory.Id,
                DurationMinutes = 60,
                CaloriesBurned = 480,
                Notes = "Evening bike ride"
            },
            new()
            {
                UserId = 2,
                ExerciseDate = DateTime.UtcNow.Date, // Today
                CategoryId = swimmingCategory.Id,
                DurationMinutes = 45,
                CaloriesBurned = 405,
                Notes = "Lap swimming"
            }
        };

        // Add all exercises to database
        DbContext.Set<Exercise>().AddRange(user1Exercises);
        DbContext.Set<Exercise>().AddRange(user2Exercises);
        DbContext.SaveChanges();
    }
}