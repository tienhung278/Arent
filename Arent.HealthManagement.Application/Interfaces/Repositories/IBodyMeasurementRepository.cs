using Arent.HealthManagement.Domain.Entities;

namespace Arent.HealthManagement.Application.Interfaces.Repositories;

public interface IBodyMeasurementRepository : IBaseRepository<BodyMeasurement>
{
    Task<IEnumerable<BodyMeasurement>> GetByUserIdAsync(int userId);
    Task<IEnumerable<BodyMeasurement>> GetByUserIdAndDateRangeAsync(int userId, DateTime startDate, DateTime endDate);
    Task<BodyMeasurement?> GetLatestByUserIdAsync(int userId);
    Task<BodyMeasurement?> GetByUserIdAndDateAsync(int userId, DateTime date);
    Task<IEnumerable<BodyMeasurement>> GetWeightTrendAsync(int userId, int months = 12);
}