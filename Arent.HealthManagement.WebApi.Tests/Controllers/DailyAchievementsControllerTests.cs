using System.Net.Http.Json;
using Arent.HealthManagement.Application.DTOs.DailyAchievements;
using Arent.HealthManagement.WebApi.Tests.Common;

namespace Arent.HealthManagement.WebApi.Tests.Controllers;

public class DailyAchievementsControllerTests : WebApiTestBase
{
    [Fact]
    public async Task GetDailyAchievement_ReturnsCorrectAchievement()
    {
        // Arrange
        var userId = 1;
        var date = DateTime.UtcNow.Date;

        // Verify the seeded data directly
        var seededAchievement = await DailyAchievementRepository.GetByUserIdAndDateAsync(userId, date);
        Assert.NotNull(seededAchievement);
        Assert.Equal(1800, seededAchievement.ConsumedCalories);
        Assert.Equal(500, seededAchievement.BurnedCalories);

        // Act
        var response = await TestClient.GetAsync($"/api/DailyAchievements/date/{date:yyyy-MM-dd}");

        // Assert
        response.EnsureSuccessStatusCode();
        var achievementDto = await response.Content.ReadFromJsonAsync<DailyAchievementDto>();

        Assert.NotNull(achievementDto);
        Assert.Equal(userId, achievementDto.UserId);
        Assert.Equal(date, achievementDto.AchievementDate.Date);
        Assert.Equal(seededAchievement.ConsumedCalories, achievementDto.ConsumedCalories);
        Assert.Equal(seededAchievement.BurnedCalories, achievementDto.BurnedCalories);
    }
}