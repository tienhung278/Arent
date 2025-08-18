using Arent.HealthManagement.Application.Interfaces.Repositories;
using Arent.HealthManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Arent.HealthManagement.Infrastructure.Persistence.Repositories;

public class MealCategoryRepository : BaseRepository<MealCategory>, IMealCategoryRepository
{
    public MealCategoryRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<MealCategory?> GetByNameAsync(string name)
    {
        return await _dbContext.Set<MealCategory>()
            .FirstOrDefaultAsync(c => c.Name.ToLower() == name.ToLower());
    }

    public async Task<IEnumerable<MealCategory>> GetAllOrderedAsync()
    {
        return await _dbContext.Set<MealCategory>()
            .OrderBy(c => c.DisplayOrder)
            .ToListAsync();
    }
}