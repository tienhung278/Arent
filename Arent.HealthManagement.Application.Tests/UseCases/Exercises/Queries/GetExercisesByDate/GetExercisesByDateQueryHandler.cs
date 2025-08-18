using Arent.HealthManagement.Application.DTOs.Exercises;
using Arent.HealthManagement.Application.Tests.Common;
using Arent.HealthManagement.Application.UseCases.Exercises.Queries.GetExercisesByDate;
using Arent.HealthManagement.Domain.Entities;
using FluentAssertions;
using Moq;

namespace Arent.HealthManagement.Application.Tests.UseCases.Exercises.Queries.GetExercisesByDate;

public class GetExercisesByDateQueryHandlerTests : ExercisesTestBase
{
    private readonly GetExercisesByDateQueryHandler _handler;

    public GetExercisesByDateQueryHandlerTests()
    {
        // Create handler with dependencies
        _handler = new GetExercisesByDateQueryHandler(
            ExerciseRepository,
            MockMapper.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnExercises_ForUser1_OnSpecificDate()
    {
        // Arrange
        var date = DateTime.UtcNow.Date; // Today
        var query = new GetExercisesByDateQuery(1, date);

        // Get exercises from repository to verify later
        var exercises = await ExerciseRepository.GetByUserIdAndDateAsync(1, date);
        var exercisesList = exercises.ToList();

        // Verify we have test data
        exercisesList.Should().NotBeEmpty();

        var exerciseDtos = exercisesList.Select(e => new ExerciseDto
        {
            Id = e.Id,
            ExerciseDate = e.ExerciseDate,
            CategoryId = e.CategoryId,
            CategoryName = e.Category?.Name ?? string.Empty,
            DurationMinutes = e.DurationMinutes,
            CaloriesBurned = e.CaloriesBurned,
            Notes = e.Notes,
            CreatedAt = e.CreatedAt
        }).ToList();

        // Setup mapper mock
        MockMapper.Setup(m => m.Map<IEnumerable<ExerciseDto>>(It.IsAny<IEnumerable<Exercise>>()))
            .Returns(exerciseDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Should().HaveCount(exercisesList.Count);

        // Verify all exercises are for user 1 and for today
        foreach (var exercise in exercisesList)
        {
            exercise.UserId.Should().Be(1);
            exercise.ExerciseDate.Date.Should().Be(date.Date);
        }
    }

    [Fact]
    public async Task Handle_ShouldReturnExercises_ForUser2_OnSpecificDate()
    {
        // Arrange
        var date = DateTime.UtcNow.Date; // Today
        var query = new GetExercisesByDateQuery(2, date);

        // Get exercises from repository to verify later
        var exercises = await ExerciseRepository.GetByUserIdAndDateAsync(2, date);
        var exercisesList = exercises.ToList();

        // Verify we have test data
        exercisesList.Should().NotBeEmpty();

        var exerciseDtos = exercisesList.Select(e => new ExerciseDto
        {
            Id = e.Id,
            ExerciseDate = e.ExerciseDate,
            CategoryId = e.CategoryId,
            CategoryName = e.Category?.Name ?? string.Empty,
            DurationMinutes = e.DurationMinutes,
            CaloriesBurned = e.CaloriesBurned,
            Notes = e.Notes,
            CreatedAt = e.CreatedAt
        }).ToList();

        // Setup mapper mock
        MockMapper.Setup(m => m.Map<IEnumerable<ExerciseDto>>(It.IsAny<IEnumerable<Exercise>>()))
            .Returns(exerciseDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Should().HaveCount(exercisesList.Count);

        // Verify all exercises are for user 2 and for today
        foreach (var exercise in exercisesList)
        {
            exercise.UserId.Should().Be(2);
            exercise.ExerciseDate.Date.Should().Be(date.Date);
        }
    }

    [Fact]
    public async Task Handle_ShouldReturnEmptyList_WhenNoExercisesExistForDate()
    {
        // Arrange
        var date = DateTime.UtcNow.Date.AddDays(-10); // A date with no exercises
        var query = new GetExercisesByDateQuery(1, date);

        // Setup mapper mock for empty list
        MockMapper.Setup(m => m.Map<IEnumerable<ExerciseDto>>(It.IsAny<IEnumerable<Exercise>>()))
            .Returns(new List<ExerciseDto>());

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_ShouldReturnEmptyList_WhenNoExercisesExistForUser()
    {
        // Arrange
        var date = DateTime.UtcNow.Date;
        var query = new GetExercisesByDateQuery(999, date); // Non-existent user ID

        // Setup mapper mock for empty list
        MockMapper.Setup(m => m.Map<IEnumerable<ExerciseDto>>(It.IsAny<IEnumerable<Exercise>>()))
            .Returns(new List<ExerciseDto>());

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Should().BeEmpty();
    }
}