using System.Net.Http.Json;
using Arent.HealthManagement.Application.Common;
using Arent.HealthManagement.Application.DTOs.HealthArticles;
using Arent.HealthManagement.WebApi.Tests.Common;

namespace Arent.HealthManagement.WebApi.Tests.Controllers;

public class HealthArticlesControllerTests : WebApiTestBase
{
    [Fact]
    public async Task GetByCategory_WithValidCategoryId_ReturnsArticlesInCategory()
    {
        // Arrange
        var categoryId = 1; // Nutrition category

        // Act
        var response = await TestClient.GetAsync($"/api/HealthArticles/category/{categoryId}");

        // Assert
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<PaginatedResult<ArticleSummaryDto>>();

        Assert.NotNull(result);
        Assert.Equal(2, result.TotalCount);
        Assert.Equal(2, result.Items.Count());
        Assert.All(result.Items, item => Assert.Equal(categoryId, item.CategoryId));
        Assert.All(result.Items, item => Assert.True(item.IsPublished));
    }

    [Fact]
    public async Task GetByCategory_WithInvalidCategoryId_ReturnsEmptyList()
    {
        // Arrange
        var categoryId = 999; // Non-existent category

        // Act
        var response = await TestClient.GetAsync($"/api/HealthArticles/category/{categoryId}");

        // Assert
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<PaginatedResult<ArticleSummaryDto>>();

        Assert.NotNull(result);
        Assert.Equal(0, result.TotalCount);
        Assert.Empty(result.Items);
    }

    [Fact]
    public async Task GetByCategory_WithAuthenticatedUser_MarksFavoritedArticles()
    {
        // Arrange
        var categoryId = 1; // Nutrition category
        var userId = 1; // This matches the userId in TestAuthHandler

        // Ensure we have a favorite for this user
        var favorite = await UserArticleFavoriteRepository.FindAsync(f => f.UserId == userId && f.ArticleId == 1);
        Assert.NotEmpty(favorite); // Verify the test data has a favorite for this user

        // Act
        var response = await TestClient.GetAsync($"/api/HealthArticles/category/{categoryId}");

        // Assert
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<PaginatedResult<ArticleSummaryDto>>();

        Assert.NotNull(result);
        Assert.Equal(2, result.TotalCount);

        // Find the article that should be favorited
        var favoritedArticle = result.Items.FirstOrDefault(a => a.Id == 1);
        Assert.NotNull(favoritedArticle);
        Assert.True(favoritedArticle.IsFavorited, "Article should be marked as favorited");

        // Other article should not be favorited
        var otherArticle = result.Items.FirstOrDefault(a => a.Id == 2);
        Assert.NotNull(otherArticle);
        Assert.False(otherArticle.IsFavorited, "Other article should not be marked as favorited");
    }
}