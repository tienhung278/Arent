using Arent.HealthManagement.Application.Common;
using Arent.HealthManagement.Application.DTOs.BodyMeasurements;
using MediatR;

namespace Arent.HealthManagement.Application.UseCases.BodyMeasurements.Queries.GetBodyMeasurementByTimePeriod;

public enum TimePeriod
{
    Day,
    Week,
    Month,
    Year
}

public class GetBodyMeasurementsByTimePeriodQuery : IRequest<Result<IEnumerable<BodyMeasurementDto>>>
{
    public GetBodyMeasurementsByTimePeriodQuery(int userId, TimePeriod period, DateTime? referenceDate = null)
    {
        UserId = userId;
        Period = period;
        ReferenceDate = referenceDate ?? DateTime.UtcNow;
    }

    public int UserId { get; }
    public TimePeriod Period { get; }
    public DateTime? ReferenceDate { get; }
}