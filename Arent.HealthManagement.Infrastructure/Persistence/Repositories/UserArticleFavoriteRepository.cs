using Arent.HealthManagement.Application.Interfaces.Repositories;
using Arent.HealthManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Arent.HealthManagement.Infrastructure.Persistence.Repositories;

public class UserArticleFavoriteRepository : BaseRepository<UserArticleFavorite>, IUserArticleFavoriteRepository
{
    public UserArticleFavoriteRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<IEnumerable<UserArticleFavorite>> GetByUserIdAsync(int userId)
    {
        return await _dbContext.Set<UserArticleFavorite>()
            .Where(f => f.UserId == userId)
            .Include(f => f.Article)
            .ThenInclude(a => a.Category)
            .ToListAsync();
    }

    public async Task<IEnumerable<HealthArticle>> GetFavoriteArticlesByUserIdAsync(int userId)
    {
        return await _dbContext.Set<UserArticleFavorite>()
            .Where(f => f.UserId == userId)
            .Include(f => f.Article)
            .ThenInclude(a => a.Category)
            .Select(f => f.Article)
            .OrderByDescending(a => a.PublishedAt)
            .ToListAsync();
    }
}