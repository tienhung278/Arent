using Arent.HealthManagement.Domain.Entities;

namespace Arent.HealthManagement.Application.Interfaces.Repositories;

public interface IMealRepository : IBaseRepository<Meal>
{
    Task<IEnumerable<Meal>> GetByUserIdAsync(int userId);
    Task<IEnumerable<Meal>> GetByUserIdAndDateAsync(int userId, DateTime date);
    Task<IEnumerable<Meal>> GetByUserIdAndDateRangeAsync(int userId, DateTime startDate, DateTime endDate);
    Task<IEnumerable<Meal>> GetRecentMealsAsync(int userId, int count = 10);
    Task<int> GetTotalCaloriesByDateAsync(int userId, DateTime date);
}