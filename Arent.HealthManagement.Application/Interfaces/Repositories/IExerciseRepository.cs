using Arent.HealthManagement.Domain.Entities;

namespace Arent.HealthManagement.Application.Interfaces.Repositories;

public interface IExerciseRepository : IBaseRepository<Exercise>
{
    Task<IEnumerable<Exercise>> GetByUserIdAsync(int userId);
    Task<IEnumerable<Exercise>> GetByUserIdAndDateAsync(int userId, DateTime date);
    Task<IEnumerable<Exercise>> GetByUserIdAndDateRangeAsync(int userId, DateTime startDate, DateTime endDate);
    Task<IEnumerable<Exercise>> GetRecentExercisesAsync(int userId, int count = 10);
    Task<int> GetTotalCaloriesBurnedByDateAsync(int userId, DateTime date);
    Task<int> GetTotalDurationByDateAsync(int userId, DateTime date);
}