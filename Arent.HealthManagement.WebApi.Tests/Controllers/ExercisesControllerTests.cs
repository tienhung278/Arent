using System.Net;
using System.Net.Http.Json;
using Arent.HealthManagement.Application.DTOs.Exercises;
using Arent.HealthManagement.WebApi.Tests.Common;

namespace Arent.HealthManagement.WebApi.Tests.Controllers;

public class ExercisesControllerTests : WebApiTestBase
{
    [Fact]
    public async Task GetExercisesByDate_ReturnsCorrectExercises()
    {
        // Arrange
        var userId = 1;
        var date = DateTime.UtcNow.Date;

        // Verify the seeded data directly
        var seededExercises = await ExerciseRepository.GetByUserIdAndDateAsync(userId, date);
        Assert.NotNull(seededExercises);
        Assert.Equal(2, seededExercises.Count());

        // Act
        var response = await TestClient.GetAsync($"/api/Exercises/date/{date:yyyy-MM-dd}");

        // Assert
        response.EnsureSuccessStatusCode();
        var exerciseDtos = await response.Content.ReadFromJsonAsync<IEnumerable<ExerciseDto>>();

        Assert.NotNull(exerciseDtos);
        Assert.Equal(2, exerciseDtos.Count());

        // Verify exercises are returned in order by time
        var orderedExercises = exerciseDtos.OrderBy(e => e.ExerciseDate).ToList();
        for (var i = 0; i < orderedExercises.Count; i++)
            Assert.Equal(orderedExercises[i].Id, exerciseDtos.ElementAt(i).Id);

        // Verify specific exercise details
        var morningExercise = exerciseDtos.First(e => e.Notes.Contains("Morning"));
        Assert.Equal(30, morningExercise.DurationMinutes);
        Assert.Equal(300, morningExercise.CaloriesBurned);
        Assert.Equal("Running", morningExercise.CategoryName);

        var eveningExercise = exerciseDtos.First(e => e.Notes.Contains("Evening"));
        Assert.Equal(45, eveningExercise.DurationMinutes);
        Assert.Equal(360, eveningExercise.CaloriesBurned);
        Assert.Equal("Weight Lifting", eveningExercise.CategoryName);
    }

    [Fact]
    public async Task GetExercisesByDate_WithPreviousDate_ReturnsCorrectExercises()
    {
        // Arrange
        var userId = 1;
        var date = DateTime.UtcNow.Date.AddDays(-1);

        // Act
        var response = await TestClient.GetAsync($"/api/Exercises/date/{date:yyyy-MM-dd}");

        // Assert
        response.EnsureSuccessStatusCode();
        var exerciseDtos = await response.Content.ReadFromJsonAsync<IEnumerable<ExerciseDto>>();

        Assert.NotNull(exerciseDtos);
        Assert.Single(exerciseDtos);

        var yogaExercise = exerciseDtos.First();
        Assert.Equal(60, yogaExercise.DurationMinutes);
        Assert.Equal(300, yogaExercise.CaloriesBurned);
        Assert.Equal("Yoga", yogaExercise.CategoryName);
        Assert.Contains("yoga", yogaExercise.Notes.ToLower());
    }

    [Fact]
    public async Task GetExercisesByDate_WithFutureDate_ReturnsError()
    {
        // Arrange
        var date = DateTime.UtcNow.Date.AddDays(1);

        // Act
        var response = await TestClient.GetAsync($"/api/Exercises/date/{date:yyyy-MM-dd}");

        // Assert
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
    }
}