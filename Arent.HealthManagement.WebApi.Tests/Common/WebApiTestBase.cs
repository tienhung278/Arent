using System.Net.Http.Headers;
using Arent.HealthManagement.Application.Interfaces;
using Arent.HealthManagement.Application.Interfaces.Repositories;
using Arent.HealthManagement.Application.Interfaces.Services;
using Arent.HealthManagement.Domain.Entities;
using Arent.HealthManagement.Domain.Enums;
using Arent.HealthManagement.Infrastructure.Persistence;
using Arent.HealthManagement.Infrastructure.Persistence.Repositories;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Arent.HealthManagement.WebApi.Tests.Common;

public class WebApiTestBase : IDisposable
{
    protected readonly IDailyAchievementRepository DailyAchievementRepository;
    protected readonly ApplicationDbContext DbContext;
    protected readonly IDiaryRepository DiaryRepository;
    protected readonly IExerciseRepository ExerciseRepository;
    protected readonly WebApplicationFactory<Program> Factory;
    protected readonly IHealthArticleRepository HealthArticleRepository;
    protected readonly IMealRepository MealRepository;
    protected readonly Mock<IAuthService> MockAuthService;
    protected readonly HttpClient TestClient;
    protected readonly IUserArticleFavoriteRepository UserArticleFavoriteRepository;
    protected readonly IUserRepository UserRepository;

    protected WebApiTestBase()
    {
        // Create a shared database context for all tests
        var databaseName = $"HealthManagementTestDb_{Guid.NewGuid()}";
        var dbContextOptions = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;

        DbContext = new ApplicationDbContext(dbContextOptions);

        // Seed the database directly
        SeedDatabase(DbContext);

        // Create repositories that use the same DbContext
        UserRepository = new UserRepository(DbContext);
        DailyAchievementRepository = new DailyAchievementRepository(DbContext);
        MealRepository = new MealRepository(DbContext);
        ExerciseRepository = new ExerciseRepository(DbContext);
        DiaryRepository = new DiaryRepository(DbContext);
        HealthArticleRepository = new HealthArticleRepository(DbContext);
        UserArticleFavoriteRepository = new UserArticleFavoriteRepository(DbContext);
        MockAuthService = new Mock<IAuthService>();

        // Configure the WebApplicationFactory to use the same database
        Factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    // Remove all existing DbContext and DbContextOptions registrations
                    var dbContextDescriptor =
                        services.SingleOrDefault(d => d.ServiceType == typeof(ApplicationDbContext));
                    if (dbContextDescriptor != null) services.Remove(dbContextDescriptor);

                    var dbContextOptionsDescriptor = services.SingleOrDefault(d =>
                        d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
                    if (dbContextOptionsDescriptor != null) services.Remove(dbContextOptionsDescriptor);

                    // Remove PostgreSQL provider registration
                    var postgresDescriptor = services.Where(d => d.ServiceType.Name.Contains("Npgsql") ||
                                                                 (d.ImplementationType != null &&
                                                                  d.ImplementationType.Name.Contains("Npgsql")))
                        .ToList();

                    foreach (var descriptor in postgresDescriptor) services.Remove(descriptor);

                    // Use the same in-memory database as our test
                    services.AddDbContext<ApplicationDbContext>(options =>
                    {
                        options.UseInMemoryDatabase(databaseName);
                    });

                    // Register repositories explicitly for the test environment
                    services.AddScoped<IUserRepository, UserRepository>();
                    services.AddScoped<IDailyAchievementRepository, DailyAchievementRepository>();
                    services.AddScoped<IBodyMeasurementRepository, BodyMeasurementRepository>();
                    services.AddScoped<IMealRepository, MealRepository>();
                    services.AddScoped<IExerciseRepository, ExerciseRepository>();
                    services.AddScoped<IDiaryRepository, DiaryRepository>();
                    services.AddScoped<IHealthArticleRepository, HealthArticleRepository>();
                    services.AddScoped<IUserArticleFavoriteRepository, UserArticleFavoriteRepository>();
                    services.AddScoped<IUnitOfWork, UnitOfWork>();

                    // Create a mock auth service
                    var mockAuthService = new Mock<IAuthService>();
                    services.AddScoped<IAuthService>(provider => mockAuthService.Object);

                    // Configure authentication for tests
                    // Remove existing authentication handlers
                    services.Remove(services.SingleOrDefault(d => d.ServiceType == typeof(JwtBearerHandler)));

                    // Configure test authentication as the default scheme
                    services.AddAuthentication(options =>
                    {
                        options.DefaultAuthenticateScheme = "Test";
                        options.DefaultChallengeScheme = "Test";
                        options.DefaultScheme = "Test";
                    }).AddScheme<AuthenticationSchemeOptions, TestAuthHandler>("Test", options => { });
                });
            });

        // Create client with default request headers for authentication
        TestClient = Factory.CreateClient();
        TestClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Test");
    }

    public void Dispose()
    {
        TestClient.Dispose();
        Factory.Dispose();
    }

    private void SeedDatabase(ApplicationDbContext dbContext)
    {
        // Add test users
        var user1 = new User("test1@example.com", "Test User 1", "password-hash-1");
        user1.SetId(1);

        var user2 = new User("test2@example.com", "Test User 2", "password-hash-2");
        user2.SetId(2);

        // Add users to database
        dbContext.Users.Add(user1);
        dbContext.Users.Add(user2);

        // Add test daily achievements
        var achievement1 = new DailyAchievement
        {
            UserId = 1,
            AchievementDate = DateTime.UtcNow.Date,
            TargetCalories = 2000,
            ConsumedCalories = 1800,
            BurnedCalories = 500,
            MealsLogged = 3,
            ExercisesLogged = 2,
            WeightLogged = true
        };

        var achievement2 = new DailyAchievement
        {
            UserId = 1,
            AchievementDate = DateTime.UtcNow.Date.AddDays(-1),
            TargetCalories = 2000,
            ConsumedCalories = 1600,
            BurnedCalories = 400,
            MealsLogged = 2,
            ExercisesLogged = 1,
            WeightLogged = false
        };

        dbContext.DailyAchievements.Add(achievement1);
        dbContext.DailyAchievements.Add(achievement2);

        // Add test meal categories
        var breakfastCategory = new MealCategory { Name = "Morning", DisplayOrder = 1 };
        breakfastCategory.SetId(1);
        var lunchCategory = new MealCategory { Name = "Lunch", DisplayOrder = 2 };
        lunchCategory.SetId(2);
        var dinnerCategory = new MealCategory { Name = "Dinner", DisplayOrder = 3 };
        dinnerCategory.SetId(3);
        var snackCategory = new MealCategory { Name = "Snack", DisplayOrder = 4 };
        snackCategory.SetId(4);

        dbContext.MealCategories.Add(breakfastCategory);
        dbContext.MealCategories.Add(lunchCategory);
        dbContext.MealCategories.Add(dinnerCategory);
        dbContext.MealCategories.Add(snackCategory);

        // Add test meals
        var meal1 = new Meal
        {
            UserId = 1,
            CategoryId = 1, // Breakfast
            MealDate = DateTime.UtcNow.Date.AddHours(8), // 8 AM
            MealName = "Oatmeal with Berries",
            Calories = 350,
            ProteinG = 12,
            CarbsG = 60,
            FatG = 8,
            FiberG = 8,
            Notes = "Test breakfast meal"
        };
        meal1.SetId(1);

        var meal2 = new Meal
        {
            UserId = 1,
            CategoryId = 2, // Lunch
            MealDate = DateTime.UtcNow.Date.AddHours(12), // 12 PM
            MealName = "Chicken Salad",
            Calories = 450,
            ProteinG = 35,
            CarbsG = 25,
            FatG = 20,
            FiberG = 5,
            Notes = "Test lunch meal"
        };
        meal2.SetId(2);

        var meal3 = new Meal
        {
            UserId = 1,
            CategoryId = 3, // Dinner
            MealDate = DateTime.UtcNow.Date.AddHours(18), // 6 PM
            MealName = "Salmon with Vegetables",
            Calories = 550,
            ProteinG = 40,
            CarbsG = 30,
            FatG = 25,
            FiberG = 6,
            Notes = "Test dinner meal"
        };
        meal3.SetId(3);

        var meal4 = new Meal
        {
            UserId = 1,
            CategoryId = 4, // Snack
            MealDate = DateTime.UtcNow.Date.AddDays(-1).AddHours(15), // 3 PM yesterday
            MealName = "Greek Yogurt",
            Calories = 150,
            ProteinG = 15,
            CarbsG = 10,
            FatG = 5,
            FiberG = 0,
            Notes = "Test snack meal from yesterday"
        };
        meal4.SetId(4);

        dbContext.Meals.Add(meal1);
        dbContext.Meals.Add(meal2);
        dbContext.Meals.Add(meal3);
        dbContext.Meals.Add(meal4);

        // Add test exercise categories
        var runningCategory = new ExerciseCategory { Name = "Running", CaloriesPerMinute = 10.0m };
        runningCategory.SetId(1);
        var weightLiftingCategory = new ExerciseCategory { Name = "Weight Lifting", CaloriesPerMinute = 8.0m };
        weightLiftingCategory.SetId(2);
        var yogaCategory = new ExerciseCategory { Name = "Yoga", CaloriesPerMinute = 5.0m };
        yogaCategory.SetId(3);

        dbContext.ExerciseCategories.Add(runningCategory);
        dbContext.ExerciseCategories.Add(weightLiftingCategory);
        dbContext.ExerciseCategories.Add(yogaCategory);

        // Add test exercises
        var exercise1 = new Exercise
        {
            UserId = 1,
            CategoryId = 1, // Running
            ExerciseDate = DateTime.UtcNow.Date.AddHours(7), // 7 AM
            DurationMinutes = 30,
            CaloriesBurned = 300,
            Notes = "Morning run"
        };
        exercise1.SetId(1);

        var exercise2 = new Exercise
        {
            UserId = 1,
            CategoryId = 2, // Weight Lifting
            ExerciseDate = DateTime.UtcNow.Date.AddHours(17), // 5 PM
            DurationMinutes = 45,
            CaloriesBurned = 360,
            Notes = "Evening workout"
        };
        exercise2.SetId(2);

        var exercise3 = new Exercise
        {
            UserId = 1,
            CategoryId = 3, // Yoga
            ExerciseDate = DateTime.UtcNow.Date.AddDays(-1).AddHours(8), // 8 AM yesterday
            DurationMinutes = 60,
            CaloriesBurned = 300,
            Notes = "Yesterday's yoga session"
        };
        exercise3.SetId(3);

        dbContext.Exercises.Add(exercise1);
        dbContext.Exercises.Add(exercise2);
        dbContext.Exercises.Add(exercise3);

        // Add test diary entries
        var diaryEntry1 = new DiaryEntry
        {
            UserId = 1,
            EntryDate = DateTime.UtcNow.Date,
            EntryTime = TimeSpan.FromHours(9),
            Title = "Morning Reflection",
            Content = "Today I'm feeling energetic and ready to tackle the day.",
            MoodRating = MoodRating.VeryGood
        };
        diaryEntry1.SetId(1);

        var diaryEntry2 = new DiaryEntry
        {
            UserId = 1,
            EntryDate = DateTime.UtcNow.Date.AddDays(-1),
            EntryTime = TimeSpan.FromHours(20),
            Title = "Evening Thoughts",
            Content = "Reflecting on yesterday's achievements. It was a productive day.",
            MoodRating = MoodRating.Good
        };
        diaryEntry2.SetId(2);

        var diaryEntry3 = new DiaryEntry
        {
            UserId = 2,
            EntryDate = DateTime.UtcNow.Date,
            EntryTime = TimeSpan.FromHours(12),
            Title = "Midday Check-in",
            Content = "Feeling a bit tired but pushing through.",
            MoodRating = MoodRating.Neutral
        };
        diaryEntry3.SetId(3);

        dbContext.DiaryEntries.Add(diaryEntry1);
        dbContext.DiaryEntries.Add(diaryEntry2);
        dbContext.DiaryEntries.Add(diaryEntry3);

        // Add test health categories
        var healthCategory1 = new HealthCategory
        {
            Name = "Nutrition",
            Slug = "nutrition",
            Description = "Articles about healthy eating and nutrition",
            DisplayOrder = 1
        };
        healthCategory1.SetId(1);

        var healthCategory2 = new HealthCategory
        {
            Name = "Fitness",
            Slug = "fitness",
            Description = "Articles about exercise and fitness",
            DisplayOrder = 2
        };
        healthCategory2.SetId(2);

        dbContext.Set<HealthCategory>().Add(healthCategory1);
        dbContext.Set<HealthCategory>().Add(healthCategory2);

        // Add test health articles
        var article1 = new HealthArticle
        {
            CategoryId = 1,
            Title = "Healthy Eating Tips",
            Slug = "healthy-eating-tips",
            Excerpt = "Learn about the best practices for healthy eating",
            Content = "This is the full content of the article about healthy eating tips.",
            Author = "Nutrition Expert",
            Tags = new[] { "nutrition", "diet", "health" },
            IsPublished = true,
            PublishedAt = DateTime.UtcNow.AddDays(-5),
            ViewCount = 120
        };
        article1.SetId(1);

        var article2 = new HealthArticle
        {
            CategoryId = 1,
            Title = "Superfoods You Should Include in Your Diet",
            Slug = "superfoods-for-your-diet",
            Excerpt = "Discover the power of superfoods",
            Content = "This is the full content of the article about superfoods.",
            Author = "Nutrition Expert",
            Tags = new[] { "nutrition", "superfoods", "diet" },
            IsPublished = true,
            PublishedAt = DateTime.UtcNow.AddDays(-3),
            ViewCount = 85
        };
        article2.SetId(2);

        var article3 = new HealthArticle
        {
            CategoryId = 2,
            Title = "Effective Home Workouts",
            Slug = "effective-home-workouts",
            Excerpt = "Stay fit with these home workout routines",
            Content = "This is the full content of the article about home workouts.",
            Author = "Fitness Trainer",
            Tags = new[] { "fitness", "workout", "home" },
            IsPublished = true,
            PublishedAt = DateTime.UtcNow.AddDays(-2),
            ViewCount = 150
        };
        article3.SetId(3);

        var article4 = new HealthArticle
        {
            CategoryId = 2,
            Title = "Benefits of Cardio Exercise",
            Slug = "benefits-of-cardio",
            Excerpt = "Why cardio is essential for your health",
            Content = "This is the full content of the article about cardio benefits.",
            Author = "Fitness Trainer",
            Tags = new[] { "fitness", "cardio", "health" },
            IsPublished = true,
            PublishedAt = DateTime.UtcNow.AddDays(-1),
            ViewCount = 95
        };
        article4.SetId(4);

        var article5 = new HealthArticle
        {
            CategoryId = 1,
            Title = "Unpublished Article",
            Slug = "unpublished-article",
            Excerpt = "This article is not published yet",
            Content = "This is the full content of an unpublished article.",
            Author = "Draft Writer",
            Tags = new[] { "draft" },
            IsPublished = false
        };
        article5.SetId(5);

        dbContext.Set<HealthArticle>().Add(article1);
        dbContext.Set<HealthArticle>().Add(article2);
        dbContext.Set<HealthArticle>().Add(article3);
        dbContext.Set<HealthArticle>().Add(article4);
        dbContext.Set<HealthArticle>().Add(article5);

        // Add test user article favorites
        var userFavorite1 = new UserArticleFavorite
        {
            UserId = 1,
            ArticleId = 1
        };
        userFavorite1.SetId(1);

        var userFavorite2 = new UserArticleFavorite
        {
            UserId = 1,
            ArticleId = 3
        };
        userFavorite2.SetId(2);

        dbContext.Set<UserArticleFavorite>().Add(userFavorite1);
        dbContext.Set<UserArticleFavorite>().Add(userFavorite2);

        // Save changes
        dbContext.SaveChanges();
    }
}