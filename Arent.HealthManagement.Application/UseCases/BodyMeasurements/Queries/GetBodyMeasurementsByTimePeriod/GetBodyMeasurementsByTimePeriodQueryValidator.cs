using Arent.HealthManagement.Application.UseCases.BodyMeasurements.Queries.GetBodyMeasurementByTimePeriod;
using FluentValidation;

namespace Arent.HealthManagement.Application.UseCases.BodyMeasurements.Queries.GetBodyMeasurementsByTimePeriod;

public class GetBodyMeasurementsByTimePeriodQueryValidator : AbstractValidator<GetBodyMeasurementsByTimePeriodQuery>
{
    public GetBodyMeasurementsByTimePeriodQueryValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0).WithMessage("User ID must be greater than 0");

        RuleFor(x => x.Period)
            .IsInEnum().WithMessage("Invalid time period");

        RuleFor(x => x.ReferenceDate)
            .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Reference date cannot be in the future");
    }
}