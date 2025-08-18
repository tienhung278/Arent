using Arent.HealthManagement.Application.Interfaces.Repositories;
using Arent.HealthManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Arent.HealthManagement.Infrastructure.Persistence.Repositories;

public class UserSessionRepository : BaseRepository<UserSession>, IUserSessionRepository
{
    public UserSessionRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<IEnumerable<UserSession>> GetByUserIdAsync(int userId)
    {
        return await _dbContext.UserSessions
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<UserSession>> GetByUserIdInDateRangeAsync(int userId, DateTime startDate,
        DateTime endDate)
    {
        return await _dbContext.UserSessions
            .Where(s => s.UserId == userId &&
                        s.CreatedAt.Date >= startDate.Date &&
                        s.CreatedAt.Date <= endDate.Date)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }

    public async Task<UserSession?> GetByRefreshTokenAsync(string refreshToken)
    {
        return await _dbContext.UserSessions
            .FirstOrDefaultAsync(s => s.RefreshToken == refreshToken);
    }

    public async Task<bool> IsRefreshTokenValidAsync(string refreshToken)
    {
        var session = await GetByRefreshTokenAsync(refreshToken);
        return session != null && !session.IsExpired();
    }

    public async Task<int> GetActiveSessionsCountAsync(int userId)
    {
        return await _dbContext.UserSessions
            .CountAsync(s => s.UserId == userId && !s.IsExpired());
    }
}