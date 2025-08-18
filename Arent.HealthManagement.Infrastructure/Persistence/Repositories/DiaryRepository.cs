using Arent.HealthManagement.Application.Interfaces.Repositories;
using Arent.HealthManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Arent.HealthManagement.Infrastructure.Persistence.Repositories;

public class DiaryRepository : BaseRepository<DiaryEntry>, IDiaryRepository
{
    public DiaryRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<IEnumerable<DiaryEntry>> GetByUserIdAsync(int userId)
    {
        return await _dbContext.Set<DiaryEntry>()
            .Where(d => d.UserId == userId)
            .OrderByDescending(d => d.EntryDate)
            .ThenByDescending(d => d.EntryTime)
            .ToListAsync();
    }

    public async Task<IEnumerable<DiaryEntry>> GetByUserIdAndDateRangeAsync(int userId, DateTime startDate,
        DateTime endDate)
    {
        return await _dbContext.Set<DiaryEntry>()
            .Where(d => d.UserId == userId &&
                        d.EntryDate.Date >= startDate.Date &&
                        d.EntryDate.Date <= endDate.Date)
            .OrderBy(d => d.EntryDate)
            .ThenBy(d => d.EntryTime)
            .ToListAsync();
    }

    public async Task<DiaryEntry?> GetByUserIdAndDateAsync(int userId, DateTime date)
    {
        return await _dbContext.Set<DiaryEntry>()
            .FirstOrDefaultAsync(d => d.UserId == userId && d.EntryDate.Date == date.Date);
    }

    public async Task<IEnumerable<DiaryEntry>> GetRecentEntriesAsync(int userId, int count = 10)
    {
        return await _dbContext.Set<DiaryEntry>()
            .Where(d => d.UserId == userId)
            .OrderByDescending(d => d.EntryDate)
            .ThenByDescending(d => d.EntryTime)
            .Take(count)
            .ToListAsync();
    }
}