using Arent.HealthManagement.Domain.Entities;

namespace Arent.HealthManagement.Application.Interfaces.Repositories;

public interface IMealCategoryRepository : IBaseRepository<MealCategory>
{
    Task<MealCategory?> GetByNameAsync(string name);
    Task<IEnumerable<MealCategory>> GetAllOrderedAsync();
}