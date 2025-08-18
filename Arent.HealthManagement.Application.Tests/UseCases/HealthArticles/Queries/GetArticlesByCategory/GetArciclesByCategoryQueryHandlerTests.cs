using Arent.HealthManagement.Application.Common;
using Arent.HealthManagement.Application.DTOs.HealthArticles;
using Arent.HealthManagement.Application.Tests.Common;
using Arent.HealthManagement.Application.UseCases.HealthArticles.Queries.GetArticlesByCategory;
using Arent.HealthManagement.Domain.Entities;
using FluentAssertions;
using Moq;

namespace Arent.HealthManagement.Application.Tests.UseCases.HealthArticles.Queries.GetArticlesByCategory;

public class GetArticlesByCategoryQueryHandlerTests : HealthArticlesTestBase
{
    private readonly GetArticlesByCategoryQueryHandler _handler;

    public GetArticlesByCategoryQueryHandlerTests()
    {
        // Create handler with dependencies
        _handler = new GetArticlesByCategoryQueryHandler(
            HealthArticleRepository,
            UserArticleFavoriteRepository,
            MockMapper.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnArticles_ForFitnessCategory()
    {
        // Arrange
        var fitnessCategory = DbContext.Set<HealthCategory>().First(c => c.Slug == "fitness");
        var query = new GetArticlesByCategoryQuery(fitnessCategory.Id);

        // Get articles from repository to verify later
        var articles = await HealthArticleRepository.GetByCategoryIdAsync(fitnessCategory.Id);
        var articlesList = articles.ToList();

        // Verify we have test data
        articlesList.Should().NotBeEmpty();

        var articleDtos = articlesList.Select(a => new ArticleSummaryDto
        {
            Id = a.Id,
            Title = a.Title,
            Slug = a.Slug,
            Excerpt = a.Excerpt,
            FeaturedImageUrl = a.FeaturedImageUrl,
            Author = a.Author,
            CategoryName = a.Category?.Name ?? string.Empty,
            PublishedAt = a.PublishedAt,
            ViewCount = a.ViewCount,
            IsFavorited = false
        }).ToList();

        var paginatedResult = new PaginatedResult<ArticleSummaryDto>(
            articleDtos,
            articleDtos.Count,
            1,
            10);

        // Setup mapper mock
        MockMapper.Setup(m => m.Map<List<ArticleSummaryDto>>(It.IsAny<List<HealthArticle>>()))
            .Returns(articleDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Items.Should().HaveCount(articlesList.Count);

        // Verify all articles are from fitness category
        foreach (var article in articlesList)
        {
            article.CategoryId.Should().Be(fitnessCategory.Id);
            article.IsPublished.Should().BeTrue();
        }
    }

    [Fact]
    public async Task Handle_ShouldReturnArticlesWithFavorites_WhenUserIdProvided()
    {
        // Arrange
        var nutritionCategory = DbContext.Set<HealthCategory>().First(c => c.Slug == "nutrition");
        var userId = 1; // User 1 has favorites
        var query = new GetArticlesByCategoryQuery(nutritionCategory.Id, userId);

        // Get articles from repository to verify later
        var articles = await HealthArticleRepository.GetByCategoryIdAsync(nutritionCategory.Id);
        var articlesList = articles.ToList();

        // Verify we have test data
        articlesList.Should().NotBeEmpty();

        // Get user favorites
        var userFavorites = await UserArticleFavoriteRepository.FindAsync(f => f.UserId == userId);
        var favoritedArticleIds = userFavorites.Select(f => f.ArticleId).ToHashSet();

        var articleDtos = articlesList.Select(a => new ArticleSummaryDto
        {
            Id = a.Id,
            Title = a.Title,
            Slug = a.Slug,
            Excerpt = a.Excerpt,
            FeaturedImageUrl = a.FeaturedImageUrl,
            Author = a.Author,
            CategoryName = a.Category?.Name ?? string.Empty,
            PublishedAt = a.PublishedAt,
            ViewCount = a.ViewCount,
            IsFavorited = favoritedArticleIds.Contains(a.Id)
        }).ToList();

        // Setup mapper mock
        MockMapper.Setup(m => m.Map<List<ArticleSummaryDto>>(It.IsAny<List<HealthArticle>>()))
            .Returns(articleDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();

        // Check if favorites are correctly marked
        foreach (var item in result.Value.Items) item.IsFavorited.Should().Be(favoritedArticleIds.Contains(item.Id));
    }

    [Fact]
    public async Task Handle_ShouldReturnEmptyList_WhenNoCategoryArticlesExist()
    {
        // Arrange
        var nonExistentCategoryId = 999; // Non-existent category ID
        var query = new GetArticlesByCategoryQuery(nonExistentCategoryId);

        // Setup mapper mock for empty list
        MockMapper.Setup(m => m.Map<List<ArticleSummaryDto>>(It.IsAny<List<HealthArticle>>()))
            .Returns(new List<ArticleSummaryDto>());

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Items.Should().BeEmpty();
        result.Value.TotalCount.Should().Be(0);
    }

    [Fact]
    public async Task Handle_ShouldReturnPaginatedResults_WhenPageSizeIsLessThanTotalCount()
    {
        // Arrange
        var fitnessCategory = DbContext.Set<HealthCategory>().First(c => c.Slug == "fitness");
        var pageSize = 1; // We have at least 2 fitness articles in test data
        var query = new GetArticlesByCategoryQuery(fitnessCategory.Id, null, 1, pageSize);

        // Get all articles from repository to verify later
        var allArticles = await HealthArticleRepository.GetByCategoryIdAsync(fitnessCategory.Id);
        var allArticlesList = allArticles.ToList();

        // Verify we have enough test data
        allArticlesList.Count.Should().BeGreaterThan(pageSize);

        // Create first page of articles
        var firstPageArticles = allArticlesList.Take(pageSize).ToList();

        var articleDtos = firstPageArticles.Select(a => new ArticleSummaryDto
        {
            Id = a.Id,
            Title = a.Title,
            Slug = a.Slug,
            Excerpt = a.Excerpt,
            FeaturedImageUrl = a.FeaturedImageUrl,
            Author = a.Author,
            CategoryName = a.Category?.Name ?? string.Empty,
            PublishedAt = a.PublishedAt,
            ViewCount = a.ViewCount,
            IsFavorited = false
        }).ToList();

        // Setup mapper mock
        MockMapper.Setup(m => m.Map<List<ArticleSummaryDto>>(It.IsAny<List<HealthArticle>>()))
            .Returns(articleDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Items.Should().HaveCount(pageSize);
        result.Value.PageSize.Should().Be(pageSize);
        result.Value.PageNumber.Should().Be(1);
        result.Value.TotalPages.Should().BeGreaterThan(1);
    }
}