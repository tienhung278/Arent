using Arent.HealthManagement.Application.Interfaces.Repositories;
using Arent.HealthManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Arent.HealthManagement.Infrastructure.Persistence.Repositories;

public class DailyAchievementRepository : BaseRepository<DailyAchievement>, IDailyAchievementRepository
{
    public DailyAchievementRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<DailyAchievement?> GetByUserIdAndDateAsync(int userId, DateTime date)
    {
        return await _dbContext.Set<DailyAchievement>()
            .FirstOrDefaultAsync(a => a.UserId == userId && a.AchievementDate.Date == date.Date);
    }

    public async Task<IEnumerable<DailyAchievement>> GetByUserIdAndDateRangeAsync(int userId, DateTime startDate,
        DateTime endDate)
    {
        return await _dbContext.Set<DailyAchievement>()
            .Where(a => a.UserId == userId &&
                        a.AchievementDate.Date >= startDate.Date &&
                        a.AchievementDate.Date <= endDate.Date)
            .OrderBy(a => a.AchievementDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<DailyAchievement>> GetRecentAchievementsAsync(int userId, int days = 30)
    {
        var startDate = DateTime.UtcNow.Date.AddDays(-days);

        return await _dbContext.Set<DailyAchievement>()
            .Where(a => a.UserId == userId && a.AchievementDate.Date >= startDate)
            .OrderByDescending(a => a.AchievementDate)
            .ToListAsync();
    }
}