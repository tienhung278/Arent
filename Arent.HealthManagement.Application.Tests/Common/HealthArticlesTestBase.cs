using Arent.HealthManagement.Application.Interfaces.Repositories;
using Arent.HealthManagement.Domain.Entities;
using Arent.HealthManagement.Infrastructure.Persistence.Repositories;
using AutoMapper;
using Moq;

namespace Arent.HealthManagement.Application.Tests.Common;

public abstract class HealthArticlesTestBase : TestBase
{
    protected readonly IHealthArticleRepository HealthArticleRepository;
    protected readonly Mock<IMapper> MockMapper;
    protected readonly IUserArticleFavoriteRepository UserArticleFavoriteRepository;

    protected HealthArticlesTestBase()
    {
        // Create and register repositories
        HealthArticleRepository = new HealthArticleRepository(DbContext);
        UserArticleFavoriteRepository = new UserArticleFavoriteRepository(DbContext);

        // Create mock mapper
        MockMapper = new Mock<IMapper>();

        // Seed test data
        SeedHealthCategories();
        SeedHealthArticles();
        SeedUserArticleFavorites();
    }

    private void SeedHealthCategories()
    {
        // Create health categories
        var categories = new List<HealthCategory>
        {
            new()
            {
                Name = "Nutrition", Slug = "nutrition", Description = "Articles about healthy eating", DisplayOrder = 1
            },
            new()
            {
                Name = "Fitness", Slug = "fitness", Description = "Articles about exercise and fitness",
                DisplayOrder = 2
            },
            new()
            {
                Name = "Mental Health", Slug = "mental-health", Description = "Articles about mental wellbeing",
                DisplayOrder = 3
            },
            new() { Name = "Sleep", Slug = "sleep", Description = "Articles about sleep health", DisplayOrder = 4 },
            new()
            {
                Name = "Wellness", Slug = "wellness", Description = "Articles about general wellness", DisplayOrder = 5
            }
        };

        // Add categories to database
        DbContext.Set<HealthCategory>().AddRange(categories);
        DbContext.SaveChanges();
    }

    private void SeedHealthArticles()
    {
        // Get the categories from the database
        var nutritionCategory = DbContext.Set<HealthCategory>().First(c => c.Slug == "nutrition");
        var fitnessCategory = DbContext.Set<HealthCategory>().First(c => c.Slug == "fitness");
        var mentalHealthCategory = DbContext.Set<HealthCategory>().First(c => c.Slug == "mental-health");
        var sleepCategory = DbContext.Set<HealthCategory>().First(c => c.Slug == "sleep");
        var wellnessCategory = DbContext.Set<HealthCategory>().First(c => c.Slug == "wellness");

        // Create test articles
        var articles = new List<HealthArticle>
        {
            new()
            {
                Title = "The Benefits of a Balanced Diet",
                Slug = "benefits-balanced-diet",
                Excerpt = "Learn about the importance of a balanced diet for overall health.",
                Content = "A balanced diet provides all the nutrients your body needs to function properly...",
                FeaturedImageUrl = "https://example.com/images/balanced-diet.jpg",
                Author = "Dr. Jane Smith",
                Tags = new[] { "nutrition", "diet", "health" },
                CategoryId = nutritionCategory.Id,
                IsPublished = true,
                PublishedAt = DateTime.UtcNow.AddDays(-10),
                ViewCount = 150
            },
            new()
            {
                Title = "Effective Cardio Workouts",
                Slug = "effective-cardio-workouts",
                Excerpt = "Discover the most effective cardio workouts for heart health.",
                Content = "Regular cardio exercise is essential for maintaining a healthy heart...",
                FeaturedImageUrl = "https://example.com/images/cardio.jpg",
                Author = "John Doe",
                Tags = new[] { "fitness", "cardio", "exercise" },
                CategoryId = fitnessCategory.Id,
                IsPublished = true,
                PublishedAt = DateTime.UtcNow.AddDays(-5),
                ViewCount = 200
            },
            new()
            {
                Title = "Strength Training for Beginners",
                Slug = "strength-training-beginners",
                Excerpt = "A guide to starting strength training for beginners.",
                Content = "Strength training is an important component of a well-rounded fitness program...",
                FeaturedImageUrl = "https://example.com/images/strength-training.jpg",
                Author = "Jane Doe",
                Tags = new[] { "fitness", "strength", "beginners" },
                CategoryId = fitnessCategory.Id,
                IsPublished = true,
                PublishedAt = DateTime.UtcNow.AddDays(-3),
                ViewCount = 120
            },
            new()
            {
                Title = "Managing Stress Through Mindfulness",
                Slug = "managing-stress-mindfulness",
                Excerpt = "Learn how mindfulness can help manage stress levels.",
                Content = "Mindfulness is a powerful tool for managing stress and improving mental health...",
                FeaturedImageUrl = "https://example.com/images/mindfulness.jpg",
                Author = "Dr. Robert Johnson",
                Tags = new[] { "mental health", "stress", "mindfulness" },
                CategoryId = mentalHealthCategory.Id,
                IsPublished = true,
                PublishedAt = DateTime.UtcNow.AddDays(-7),
                ViewCount = 180
            },
            new()
            {
                Title = "Improving Sleep Quality",
                Slug = "improving-sleep-quality",
                Excerpt = "Tips for improving your sleep quality and duration.",
                Content = "Quality sleep is essential for physical and mental health...",
                FeaturedImageUrl = "https://example.com/images/sleep.jpg",
                Author = "Dr. Sarah Williams",
                Tags = new[] { "sleep", "health", "wellness" },
                CategoryId = sleepCategory.Id,
                IsPublished = true,
                PublishedAt = DateTime.UtcNow.AddDays(-2),
                ViewCount = 90
            },
            new()
            {
                Title = "Holistic Wellness Practices",
                Slug = "holistic-wellness-practices",
                Excerpt = "Explore holistic approaches to overall wellness.",
                Content = "Holistic wellness involves caring for the whole person...",
                FeaturedImageUrl = "https://example.com/images/holistic.jpg",
                Author = "Maria Garcia",
                Tags = new[] { "wellness", "holistic", "health" },
                CategoryId = wellnessCategory.Id,
                IsPublished = true,
                PublishedAt = DateTime.UtcNow.AddDays(-1),
                ViewCount = 75
            },
            new()
            {
                Title = "Unpublished Article",
                Slug = "unpublished-article",
                Excerpt = "This is an unpublished article.",
                Content = "This article is not published yet...",
                Author = "Draft Author",
                CategoryId = wellnessCategory.Id,
                IsPublished = false
            }
        };

        // Add articles to database
        DbContext.Set<HealthArticle>().AddRange(articles);
        DbContext.SaveChanges();
    }

    private void SeedUserArticleFavorites()
    {
        // Get users and articles
        var user1 = DbContext.Users.First(u => u.Id == 1);
        var user2 = DbContext.Users.First(u => u.Id == 2);

        var article1 = DbContext.Set<HealthArticle>().First(a => a.Slug == "benefits-balanced-diet");
        var article2 = DbContext.Set<HealthArticle>().First(a => a.Slug == "effective-cardio-workouts");
        var article3 = DbContext.Set<HealthArticle>().First(a => a.Slug == "managing-stress-mindfulness");

        // Create user article favorites
        var favorites = new List<UserArticleFavorite>
        {
            new()
            {
                UserId = user1.Id,
                ArticleId = article1.Id
            },
            new()
            {
                UserId = user1.Id,
                ArticleId = article2.Id
            },
            new()
            {
                UserId = user2.Id,
                ArticleId = article3.Id
            }
        };

        // Add favorites to database
        DbContext.Set<UserArticleFavorite>().AddRange(favorites);
        DbContext.SaveChanges();
    }
}