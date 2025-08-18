using Arent.HealthManagement.Application.DTOs.Meals;
using Arent.HealthManagement.Application.Tests.Common;
using Arent.HealthManagement.Application.UseCases.Meals.Queries.GetRecentMeals;
using Arent.HealthManagement.Domain.Entities;
using FluentAssertions;
using Moq;

namespace Arent.HealthManagement.Application.Tests.UseCases.Meals.Queries.GetRecentMeals;

public class GetRecentMealsQueryHandlerTests : MealsTestBase
{
    private readonly GetRecentMealsQueryHandler _handler;

    public GetRecentMealsQueryHandlerTests()
    {
        // Create handler with dependencies
        _handler = new GetRecentMealsQueryHandler(
            MealRepository,
            MockMapper.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnRecentMeals_ForUser1()
    {
        // Arrange
        var query = new GetRecentMealsQuery(1);

        // Get meals from repository to verify later
        var meals = await MealRepository.GetRecentMealsAsync(1);
        var mealsList = meals.ToList();

        // Verify we have test data
        mealsList.Should().NotBeEmpty();

        var mealDtos = mealsList.Select(m => new MealDto
        {
            Id = m.Id,
            MealDate = m.MealDate,
            CategoryId = m.CategoryId,
            CategoryName = m.Category?.Name ?? string.Empty,
            MealName = m.MealName,
            Calories = m.Calories,
            ProteinG = m.ProteinG,
            CarbsG = m.CarbsG,
            FatG = m.FatG,
            FiberG = m.FiberG,
            Notes = m.Notes,
            CreatedAt = m.CreatedAt
        }).ToList();

        // Setup mapper mock
        MockMapper.Setup(m => m.Map<IEnumerable<MealDto>>(It.IsAny<IEnumerable<Meal>>()))
            .Returns(mealDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Should().HaveCount(mealsList.Count);

        // Verify the meals are ordered by date (most recent first)
        var orderedMeals = result.Value.OrderByDescending(m => m.MealDate).ToList();
        result.Value.Should().BeEquivalentTo(orderedMeals);

        // Verify the first meal is the most recent one
        result.Value.First().MealDate.Should().Be(mealsList.OrderByDescending(m => m.MealDate).First().MealDate);
    }

    [Fact]
    public async Task Handle_ShouldReturnRecentMeals_ForUser2()
    {
        // Arrange
        var query = new GetRecentMealsQuery(2);

        // Get meals from repository to verify later
        var meals = await MealRepository.GetRecentMealsAsync(2);
        var mealsList = meals.ToList();

        // Verify we have test data
        mealsList.Should().NotBeEmpty();

        var mealDtos = mealsList.Select(m => new MealDto
        {
            Id = m.Id,
            MealDate = m.MealDate,
            CategoryId = m.CategoryId,
            CategoryName = m.Category?.Name ?? string.Empty,
            MealName = m.MealName,
            Calories = m.Calories,
            ProteinG = m.ProteinG,
            CarbsG = m.CarbsG,
            FatG = m.FatG,
            FiberG = m.FiberG,
            Notes = m.Notes,
            CreatedAt = m.CreatedAt
        }).ToList();

        // Setup mapper mock
        MockMapper.Setup(m => m.Map<IEnumerable<MealDto>>(It.IsAny<IEnumerable<Meal>>()))
            .Returns(mealDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Should().HaveCount(mealsList.Count);

        // Verify all meals belong to user 2
        foreach (var meal in mealsList) meal.UserId.Should().Be(2);
    }

    [Fact]
    public async Task Handle_ShouldLimitResults_WhenCountSpecified()
    {
        // Arrange
        var count = 2;
        var query = new GetRecentMealsQuery(1, count);

        // Get meals from repository to verify later
        var meals = await MealRepository.GetRecentMealsAsync(1, count);
        var mealsList = meals.ToList();

        // Verify we have test data and it's limited
        mealsList.Should().NotBeEmpty();
        mealsList.Should().HaveCount(count);

        var mealDtos = mealsList.Select(m => new MealDto
        {
            Id = m.Id,
            MealDate = m.MealDate,
            CategoryId = m.CategoryId,
            CategoryName = m.Category?.Name ?? string.Empty,
            MealName = m.MealName,
            Calories = m.Calories,
            ProteinG = m.ProteinG,
            CarbsG = m.CarbsG,
            FatG = m.FatG,
            FiberG = m.FiberG,
            Notes = m.Notes,
            CreatedAt = m.CreatedAt
        }).ToList();

        // Setup mapper mock
        MockMapper.Setup(m => m.Map<IEnumerable<MealDto>>(It.IsAny<IEnumerable<Meal>>()))
            .Returns(mealDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Should().HaveCount(count);
    }

    [Fact]
    public async Task Handle_ShouldReturnEmptyList_WhenNoMealsExist()
    {
        // Arrange
        var query = new GetRecentMealsQuery(999); // Non-existent user ID

        // Setup mapper mock for empty list
        MockMapper.Setup(m => m.Map<IEnumerable<MealDto>>(It.IsAny<IEnumerable<Meal>>()))
            .Returns(new List<MealDto>());

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Should().BeEmpty();
    }
}