using Arent.HealthManagement.Domain.Entities;

namespace Arent.HealthManagement.Application.Interfaces.Repositories;

public interface IDiaryRepository : IBaseRepository<DiaryEntry>
{
    Task<IEnumerable<DiaryEntry>> GetByUserIdAsync(int userId);
    Task<IEnumerable<DiaryEntry>> GetByUserIdAndDateRangeAsync(int userId, DateTime startDate, DateTime endDate);
    Task<DiaryEntry?> GetByUserIdAndDateAsync(int userId, DateTime date);
    Task<IEnumerable<DiaryEntry>> GetRecentEntriesAsync(int userId, int count = 10);
}