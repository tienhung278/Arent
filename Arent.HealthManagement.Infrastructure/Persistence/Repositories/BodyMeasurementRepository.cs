using Arent.HealthManagement.Application.Interfaces.Repositories;
using Arent.HealthManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Arent.HealthManagement.Infrastructure.Persistence.Repositories;

public class BodyMeasurementRepository : BaseRepository<BodyMeasurement>, IBodyMeasurementRepository
{
    public BodyMeasurementRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<IEnumerable<BodyMeasurement>> GetByUserIdAsync(int userId)
    {
        return await _dbContext.Set<BodyMeasurement>()
            .Where(m => m.UserId == userId)
            .OrderByDescending(m => m.MeasurementDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<BodyMeasurement>> GetByUserIdAndDateRangeAsync(int userId, DateTime startDate,
        DateTime endDate)
    {
        return await _dbContext.Set<BodyMeasurement>()
            .Where(m => m.UserId == userId &&
                        m.MeasurementDate.Date >= startDate.Date &&
                        m.MeasurementDate.Date <= endDate.Date)
            .OrderBy(m => m.MeasurementDate)
            .ToListAsync();
    }

    public async Task<BodyMeasurement?> GetLatestByUserIdAsync(int userId)
    {
        return await _dbContext.Set<BodyMeasurement>()
            .Where(m => m.UserId == userId)
            .OrderByDescending(m => m.MeasurementDate)
            .FirstOrDefaultAsync();
    }

    public async Task<BodyMeasurement?> GetByUserIdAndDateAsync(int userId, DateTime date)
    {
        return await _dbContext.Set<BodyMeasurement>()
            .FirstOrDefaultAsync(m => m.UserId == userId && m.MeasurementDate.Date == date.Date);
    }

    public async Task<IEnumerable<BodyMeasurement>> GetWeightTrendAsync(int userId, int months = 12)
    {
        var startDate = DateTime.UtcNow.Date.AddMonths(-months);

        return await _dbContext.Set<BodyMeasurement>()
            .Where(m => m.UserId == userId &&
                        m.MeasurementDate.Date >= startDate &&
                        m.WeightKg.HasValue)
            .OrderBy(m => m.MeasurementDate)
            .ToListAsync();
    }
}