using Arent.HealthManagement.Application.Interfaces.Repositories;
using Arent.HealthManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Arent.HealthManagement.Infrastructure.Persistence.Repositories;

public class ExerciseRepository : BaseRepository<Exercise>, IExerciseRepository
{
    public ExerciseRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<IEnumerable<Exercise>> GetByUserIdAsync(int userId)
    {
        return await _dbContext.Set<Exercise>()
            .Where(e => e.UserId == userId)
            .OrderByDescending(e => e.ExerciseDate)
            .Include(e => e.Category)
            .ToListAsync();
    }

    public async Task<IEnumerable<Exercise>> GetByUserIdAndDateAsync(int userId, DateTime date)
    {
        return await _dbContext.Set<Exercise>()
            .Where(e => e.UserId == userId && e.ExerciseDate.Date == date.Date)
            .OrderBy(e => e.ExerciseDate)
            .Include(e => e.Category)
            .ToListAsync();
    }

    public async Task<IEnumerable<Exercise>> GetByUserIdAndDateRangeAsync(int userId, DateTime startDate,
        DateTime endDate)
    {
        return await _dbContext.Set<Exercise>()
            .Where(e => e.UserId == userId &&
                        e.ExerciseDate.Date >= startDate.Date &&
                        e.ExerciseDate.Date <= endDate.Date)
            .OrderBy(e => e.ExerciseDate)
            .Include(e => e.Category)
            .ToListAsync();
    }

    public async Task<IEnumerable<Exercise>> GetRecentExercisesAsync(int userId, int count = 10)
    {
        return await _dbContext.Set<Exercise>()
            .Where(e => e.UserId == userId)
            .OrderByDescending(e => e.ExerciseDate)
            .Include(e => e.Category)
            .Take(count)
            .ToListAsync();
    }

    public async Task<int> GetTotalCaloriesBurnedByDateAsync(int userId, DateTime date)
    {
        var exercises = await _dbContext.Set<Exercise>()
            .Where(e => e.UserId == userId && e.ExerciseDate.Date == date.Date && e.CaloriesBurned.HasValue)
            .ToListAsync();

        return exercises.Sum(e => e.CaloriesBurned ?? 0);
    }

    public async Task<int> GetTotalDurationByDateAsync(int userId, DateTime date)
    {
        var exercises = await _dbContext.Set<Exercise>()
            .Where(e => e.UserId == userId && e.ExerciseDate.Date == date.Date)
            .ToListAsync();

        return exercises.Sum(e => e.DurationMinutes);
    }
}