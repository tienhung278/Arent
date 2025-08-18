using System.Net.Http.Json;
using Arent.HealthManagement.Application.DTOs.Diary;
using Arent.HealthManagement.WebApi.Tests.Common;

namespace Arent.HealthManagement.WebApi.Tests.Controllers;

public class DiaryControllerTests : WebApiTestBase
{
    [Fact]
    public async Task GetByDate_ReturnsCorrectDiaryEntries()
    {
        // Arrange
        var userId = 1;
        var date = DateTime.UtcNow.Date;

        // Act
        var response = await TestClient.GetAsync($"/api/Diary/date/{date:yyyy-MM-dd}");

        // Assert
        response.EnsureSuccessStatusCode();
        var diaryEntries = await response.Content.ReadFromJsonAsync<List<DiaryEntryDto>>();

        Assert.NotNull(diaryEntries);
        Assert.Single(diaryEntries);
        Assert.Equal(1, diaryEntries[0].Id);
        Assert.Equal(userId, diaryEntries[0].UserId);
        Assert.Equal(date, diaryEntries[0].EntryDate.Date);
        Assert.Equal("Morning Reflection", diaryEntries[0].Title);
        Assert.Equal("Today I'm feeling energetic and ready to tackle the day.", diaryEntries[0].Content);
        Assert.Equal("VeryGood", diaryEntries[0].MoodDescription);
    }

    [Fact]
    public async Task GetByDate_WithPastDate_ReturnsCorrectDiaryEntries()
    {
        // Arrange
        var userId = 1;
        var date = DateTime.UtcNow.Date.AddDays(-1);

        // Act
        var response = await TestClient.GetAsync($"/api/Diary/date/{date:yyyy-MM-dd}");

        // Assert
        response.EnsureSuccessStatusCode();
        var diaryEntries = await response.Content.ReadFromJsonAsync<List<DiaryEntryDto>>();

        Assert.NotNull(diaryEntries);
        Assert.Single(diaryEntries);
        Assert.Equal(2, diaryEntries[0].Id);
        Assert.Equal(userId, diaryEntries[0].UserId);
        Assert.Equal(date, diaryEntries[0].EntryDate.Date);
        Assert.Equal("Evening Thoughts", diaryEntries[0].Title);
        Assert.Equal("Reflecting on yesterday's achievements. It was a productive day.", diaryEntries[0].Content);
        Assert.Equal("Good", diaryEntries[0].MoodDescription);
    }

    [Fact]
    public async Task GetByDate_WithNonExistentDate_ReturnsEmptyList()
    {
        // Arrange
        var userId = 1;
        var date = DateTime.UtcNow.Date.AddDays(-7); // A date with no entries

        // Act
        var response = await TestClient.GetAsync($"/api/Diary/date/{date:yyyy-MM-dd}");

        // Assert
        response.EnsureSuccessStatusCode();
        var diaryEntries = await response.Content.ReadFromJsonAsync<List<DiaryEntryDto>>();

        Assert.NotNull(diaryEntries);
        Assert.Empty(diaryEntries);
    }
}