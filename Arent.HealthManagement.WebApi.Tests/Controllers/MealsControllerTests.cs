using System.Net.Http.Json;
using Arent.HealthManagement.Application.DTOs.Meals;
using Arent.HealthManagement.WebApi.Tests.Common;

namespace Arent.HealthManagement.WebApi.Tests.Controllers;

public class MealsControllerTests : WebApiTestBase
{
    [Fact]
    public async Task GetRecentMeals_ReturnsCorrectMeals()
    {
        // Arrange
        var userId = 1;
        var count = 10;

        // Verify the seeded data directly
        var seededMeals = await MealRepository.GetRecentMealsAsync(userId, count);
        Assert.NotNull(seededMeals);
        Assert.Equal(4, seededMeals.Count());

        // Act
        var response = await TestClient.GetAsync($"/api/Meals/recent?count={count}");

        // Assert
        response.EnsureSuccessStatusCode();
        var mealDtos = await response.Content.ReadFromJsonAsync<IEnumerable<MealDto>>();

        Assert.NotNull(mealDtos);
        Assert.Equal(4, mealDtos.Count());

        // Verify the most recent meal is first
        var firstMeal = mealDtos.First();
        Assert.Equal("Salmon with Vegetables", firstMeal.MealName);
        Assert.Equal(550, firstMeal.Calories);

        // Verify all meals are returned in descending order by date
        var orderedMeals = mealDtos.OrderByDescending(m => m.MealDate).ToList();
        for (var i = 0; i < orderedMeals.Count; i++) Assert.Equal(orderedMeals[i].Id, mealDtos.ElementAt(i).Id);
    }

    [Fact]
    public async Task GetRecentMeals_WithLimitedCount_ReturnsCorrectNumberOfMeals()
    {
        // Arrange
        var userId = 1;
        var count = 2;

        // Act
        var response = await TestClient.GetAsync($"/api/Meals/recent?count={count}");

        // Assert
        response.EnsureSuccessStatusCode();
        var mealDtos = await response.Content.ReadFromJsonAsync<IEnumerable<MealDto>>();

        Assert.NotNull(mealDtos);
        Assert.Equal(2, mealDtos.Count());

        // Verify the most recent meals are returned
        var mealNames = mealDtos.Select(m => m.MealName).ToList();
        Assert.Contains("Salmon with Vegetables", mealNames);
        Assert.Contains("Chicken Salad", mealNames);
    }
}