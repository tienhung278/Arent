using Arent.HealthManagement.Domain.Entities;

namespace Arent.HealthManagement.Application.Interfaces.Repositories;

public interface IHealthArticleRepository : IBaseRepository<HealthArticle>
{
    Task<IEnumerable<HealthArticle>> GetPublishedArticlesAsync();
    Task<IEnumerable<HealthArticle>> GetByCategoryIdAsync(int categoryId);
    Task<IEnumerable<HealthArticle>> GetFeaturedArticlesAsync(int count = 5);
    Task<HealthArticle?> GetBySlugAsync(string slug);
    Task<IEnumerable<HealthArticle>> SearchArticlesAsync(string searchTerm);
}