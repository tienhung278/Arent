using Arent.HealthManagement.Application.Interfaces.Repositories;
using Arent.HealthManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Arent.HealthManagement.Infrastructure.Persistence.Repositories;

public class MealRepository : BaseRepository<Meal>, IMealRepository
{
    public MealRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<IEnumerable<Meal>> GetByUserIdAsync(int userId)
    {
        return await _dbContext.Set<Meal>()
            .Where(m => m.UserId == userId)
            .OrderByDescending(m => m.MealDate)
            .Include(m => m.Category)
            .ToListAsync();
    }

    public async Task<IEnumerable<Meal>> GetByUserIdAndDateAsync(int userId, DateTime date)
    {
        return await _dbContext.Set<Meal>()
            .Where(m => m.UserId == userId && m.MealDate.Date == date.Date)
            .OrderBy(m => m.Category.DisplayOrder)
            .ThenBy(m => m.MealDate)
            .Include(m => m.Category)
            .ToListAsync();
    }

    public async Task<IEnumerable<Meal>> GetByUserIdAndDateRangeAsync(int userId, DateTime startDate, DateTime endDate)
    {
        return await _dbContext.Set<Meal>()
            .Where(m => m.UserId == userId &&
                        m.MealDate.Date >= startDate.Date &&
                        m.MealDate.Date <= endDate.Date)
            .OrderBy(m => m.MealDate)
            .ThenBy(m => m.Category.DisplayOrder)
            .Include(m => m.Category)
            .ToListAsync();
    }

    public async Task<IEnumerable<Meal>> GetRecentMealsAsync(int userId, int count = 10)
    {
        return await _dbContext.Set<Meal>()
            .Where(m => m.UserId == userId)
            .OrderByDescending(m => m.MealDate)
            .ThenBy(m => m.Category.DisplayOrder)
            .Include(m => m.Category)
            .Take(count)
            .ToListAsync();
    }

    public async Task<int> GetTotalCaloriesByDateAsync(int userId, DateTime date)
    {
        var meals = await _dbContext.Set<Meal>()
            .Where(m => m.UserId == userId && m.MealDate.Date == date.Date && m.Calories.HasValue)
            .ToListAsync();

        return meals.Sum(m => m.Calories ?? 0);
    }
}