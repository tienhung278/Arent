using Arent.HealthManagement.Application.Common;
using Arent.HealthManagement.Application.DTOs.BodyMeasurements;
using Arent.HealthManagement.Application.Interfaces.Repositories;
using AutoMapper;
using MediatR;

namespace Arent.HealthManagement.Application.UseCases.BodyMeasurements.Queries.GetBodyMeasurementByTimePeriod;

public class GetBodyMeasurementsByTimePeriodQueryHandler : IRequestHandler<GetBodyMeasurementsByTimePeriodQuery,
    Result<IEnumerable<BodyMeasurementDto>>>
{
    private readonly IBodyMeasurementRepository _bodyMeasurementRepository;
    private readonly IMapper _mapper;

    public GetBodyMeasurementsByTimePeriodQueryHandler(
        IBodyMeasurementRepository bodyMeasurementRepository,
        IMapper mapper)
    {
        _bodyMeasurementRepository = bodyMeasurementRepository;
        _mapper = mapper;
    }

    public async Task<Result<IEnumerable<BodyMeasurementDto>>> Handle(GetBodyMeasurementsByTimePeriodQuery request,
        CancellationToken cancellationToken)
    {
        var referenceDate = request.ReferenceDate!.Value.Date;
        DateTime startDate, endDate;

        switch (request.Period)
        {
            case TimePeriod.Day:
                startDate = referenceDate;
                endDate = referenceDate.AddDays(1).AddSeconds(-1);
                break;
            case TimePeriod.Week:
                // Get the first day of the week (Monday)
                var diff = (7 + (referenceDate.DayOfWeek - DayOfWeek.Monday)) % 7;
                startDate = referenceDate.AddDays(-diff);
                endDate = startDate.AddDays(7).AddSeconds(-1);
                break;
            case TimePeriod.Month:
                startDate = new DateTime(referenceDate.Year, referenceDate.Month, 1);
                endDate = startDate.AddMonths(1).AddSeconds(-1);
                break;
            case TimePeriod.Year:
                startDate = new DateTime(referenceDate.Year, 1, 1);
                endDate = startDate.AddYears(1).AddSeconds(-1);
                break;
            default:
                return Result<IEnumerable<BodyMeasurementDto>>.Failure("Invalid time period specified");
        }

        var measurements = await _bodyMeasurementRepository.GetByUserIdAndDateRangeAsync(request.UserId,
            DateTime.SpecifyKind(startDate.Date, DateTimeKind.Utc),
            DateTime.SpecifyKind(endDate.Date, DateTimeKind.Utc));

        if (!measurements.Any()) return Result<IEnumerable<BodyMeasurementDto>>.Success(new List<BodyMeasurementDto>());

        var measurementDtos = _mapper.Map<IEnumerable<BodyMeasurementDto>>(measurements);

        return Result<IEnumerable<BodyMeasurementDto>>.Success(measurementDtos);
    }
}