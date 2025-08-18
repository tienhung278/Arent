using Arent.HealthManagement.Domain.Entities;

namespace Arent.HealthManagement.Application.Interfaces.Repositories;

public interface IDailyAchievementRepository : IBaseRepository<DailyAchievement>
{
    Task<DailyAchievement?> GetByUserIdAndDateAsync(int userId, DateTime date);
    Task<IEnumerable<DailyAchievement>> GetByUserIdAndDateRangeAsync(int userId, DateTime startDate, DateTime endDate);
    Task<IEnumerable<DailyAchievement>> GetRecentAchievementsAsync(int userId, int days = 30);
}