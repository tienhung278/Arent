using Arent.HealthManagement.Application.Interfaces.Repositories;
using Arent.HealthManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Arent.HealthManagement.Infrastructure.Persistence.Repositories;

public class HealthArticleRepository : BaseRepository<HealthArticle>, IHealthArticleRepository
{
    public HealthArticleRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<IEnumerable<HealthArticle>> GetPublishedArticlesAsync()
    {
        return await _dbContext.Set<HealthArticle>()
            .Where(a => a.IsPublished)
            .OrderByDescending(a => a.PublishedAt)
            .Include(a => a.Category)
            .ToListAsync();
    }

    public async Task<IEnumerable<HealthArticle>> GetByCategoryIdAsync(int categoryId)
    {
        return await _dbContext.Set<HealthArticle>()
            .Where(a => a.CategoryId == categoryId && a.IsPublished)
            .OrderByDescending(a => a.PublishedAt)
            .Include(a => a.Category)
            .ToListAsync();
    }

    public async Task<IEnumerable<HealthArticle>> GetFeaturedArticlesAsync(int count = 5)
    {
        return await _dbContext.Set<HealthArticle>()
            .Where(a => a.IsPublished)
            .OrderByDescending(a => a.PublishedAt)
            .ThenByDescending(a => a.ViewCount)
            .Include(a => a.Category)
            .Take(count)
            .ToListAsync();
    }

    public async Task<HealthArticle?> GetBySlugAsync(string slug)
    {
        return await _dbContext.Set<HealthArticle>()
            .Include(a => a.Category)
            .FirstOrDefaultAsync(a => a.Slug == slug);
    }

    public async Task<IEnumerable<HealthArticle>> SearchArticlesAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return await GetPublishedArticlesAsync();

        searchTerm = searchTerm.ToLower();

        return await _dbContext.Set<HealthArticle>()
            .Where(a => a.IsPublished &&
                        (a.Title.ToLower().Contains(searchTerm) ||
                         (a.Content != null && a.Content.ToLower().Contains(searchTerm)) ||
                         (a.Excerpt != null && a.Excerpt.ToLower().Contains(searchTerm)) ||
                         (a.Tags != null && a.Tags.Any(t => t.ToLower().Contains(searchTerm)))))
            .OrderByDescending(a => a.PublishedAt)
            .Include(a => a.Category)
            .ToListAsync();
    }
}