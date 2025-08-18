using Arent.HealthManagement.Domain.Entities;
using Arent.HealthManagement.Infrastructure.Persistence;
using Arent.HealthManagement.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Arent.HealthManagement.Infrastructure.Tests.Repositories;

public class DailyAchievementRepositoryTests
{
    private readonly DbContextOptions<ApplicationDbContext> _options;

    public DailyAchievementRepositoryTests()
    {
        _options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase("DailyAchievementTestDb")
            .Options;

        // Seed the database
        using var context = new ApplicationDbContext(_options);
        SeedDatabase(context);
    }

    private void SeedDatabase(ApplicationDbContext context)
    {
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();

        var user = new User
        {
            Username = "testuser",
            Email = "test@example.com",
            PasswordHash = "hash"
        };

        context.Users.Add(user);
        context.SaveChanges(); // Save user first to get generated Id

        var achievements = new List<DailyAchievement>
        {
            new()
            {
                UserId = user.Id, // Use the generated Id
                AchievementDate = DateTime.UtcNow.Date,
                TargetCalories = 2000,
                ConsumedCalories = 1800,
                BurnedCalories = 500,
                MealsLogged = 3,
                ExercisesLogged = 2,
                WeightLogged = true
            },
            new()
            {
                UserId = user.Id, // Use the generated Id
                AchievementDate = DateTime.UtcNow.Date.AddDays(-1),
                TargetCalories = 2000,
                ConsumedCalories = 1900,
                BurnedCalories = 400,
                MealsLogged = 4,
                ExercisesLogged = 1,
                WeightLogged = false
            },
            new()
            {
                UserId = user.Id, // Use the generated Id
                AchievementDate = DateTime.UtcNow.Date.AddDays(-10),
                TargetCalories = 2000,
                ConsumedCalories = 2100,
                BurnedCalories = 300,
                MealsLogged = 3,
                ExercisesLogged = 1,
                WeightLogged = true
            }
        };

        context.DailyAchievements.AddRange(achievements);
        context.SaveChanges();
    }

    [Fact]
    public async Task GetByUserIdAndDateAsync_ShouldReturnCorrectAchievement()
    {
        // Arrange
        using var context = new ApplicationDbContext(_options);
        var repository = new DailyAchievementRepository(context);
        var userId = context.Users.First().Id; // Get the actual generated user Id
        var date = DateTime.UtcNow.Date;

        // Act
        var achievement = await repository.GetByUserIdAndDateAsync(userId, date);

        // Assert
        Assert.NotNull(achievement);
        Assert.Equal(userId, achievement.UserId);
        Assert.Equal(date.Date, achievement.AchievementDate.Date);
        Assert.Equal(1800, achievement.ConsumedCalories);
        Assert.Equal(500, achievement.BurnedCalories);
    }

    [Fact]
    public async Task GetByUserIdAndDateRangeAsync_ShouldReturnCorrectAchievements()
    {
        // Arrange
        using var context = new ApplicationDbContext(_options);
        var repository = new DailyAchievementRepository(context);
        var userId = context.Users.First().Id; // Get the actual generated user Id
        var startDate = DateTime.UtcNow.Date.AddDays(-5);
        var endDate = DateTime.UtcNow.Date;

        // Act
        var achievements = await repository.GetByUserIdAndDateRangeAsync(userId, startDate, endDate);

        // Assert
        var achievementsList = achievements.ToList();
        Assert.Equal(2, achievementsList.Count);
        Assert.All(achievementsList, a => Assert.Equal(userId, a.UserId));
        Assert.All(achievementsList,
            a => Assert.True(a.AchievementDate.Date >= startDate.Date && a.AchievementDate.Date <= endDate.Date));
    }

    [Fact]
    public async Task GetRecentAchievementsAsync_ShouldReturnCorrectAchievements()
    {
        // Arrange
        using var context = new ApplicationDbContext(_options);
        var repository = new DailyAchievementRepository(context);
        var userId = context.Users.First().Id; // Get the actual generated user Id
        var days = 7;

        // Act
        var achievements = await repository.GetRecentAchievementsAsync(userId, days);

        // Assert
        var achievementsList = achievements.ToList();
        Assert.Equal(2, achievementsList.Count);
        Assert.All(achievementsList, a => Assert.Equal(userId, a.UserId));

        // Verify they're ordered by date descending
        Assert.True(achievementsList[0].AchievementDate >= achievementsList[1].AchievementDate);
    }
}