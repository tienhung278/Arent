using Arent.HealthManagement.Domain.Entities;

namespace Arent.HealthManagement.Application.Interfaces.Repositories;

public interface IUserArticleFavoriteRepository : IBaseRepository<UserArticleFavorite>
{
    Task<IEnumerable<UserArticleFavorite>> GetByUserIdAsync(int userId);
    Task<IEnumerable<HealthArticle>> GetFavoriteArticlesByUserIdAsync(int userId);
}