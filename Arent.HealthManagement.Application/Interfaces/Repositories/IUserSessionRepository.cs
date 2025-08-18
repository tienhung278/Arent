using Arent.HealthManagement.Domain.Entities;

namespace Arent.HealthManagement.Application.Interfaces.Repositories;

public interface IUserSessionRepository : IBaseRepository<UserSession>
{
    Task<IEnumerable<UserSession>> GetByUserIdAsync(int userId);
    Task<IEnumerable<UserSession>> GetByUserIdInDateRangeAsync(int userId, DateTime startDate, DateTime endDate);
    Task<UserSession?> GetByRefreshTokenAsync(string refreshToken);
    Task<bool> IsRefreshTokenValidAsync(string refreshToken);
    Task<int> GetActiveSessionsCountAsync(int userId);
}