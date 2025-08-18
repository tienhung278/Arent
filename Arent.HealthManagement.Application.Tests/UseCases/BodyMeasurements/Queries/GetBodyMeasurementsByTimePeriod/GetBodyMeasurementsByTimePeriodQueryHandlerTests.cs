using Arent.HealthManagement.Application.DTOs.BodyMeasurements;
using Arent.HealthManagement.Application.Tests.Common;
using Arent.HealthManagement.Application.UseCases.BodyMeasurements.Queries.GetBodyMeasurementByTimePeriod;
using Arent.HealthManagement.Domain.Entities;
using FluentAssertions;
using Moq;

namespace Arent.HealthManagement.Application.Tests.UseCases.BodyMeasurements.Queries.GetBodyMeasurementsByTimePeriod;

public class GetBodyMeasurementsByTimePeriodQueryHandlerTests : BodyMeasurementsTestBase
{
    private readonly GetBodyMeasurementsByTimePeriodQueryHandler _handler;

    public GetBodyMeasurementsByTimePeriodQueryHandlerTests()
    {
        // Create handler with dependencies
        _handler = new GetBodyMeasurementsByTimePeriodQueryHandler(BodyMeasurementRepository, MockMapper.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnMeasurementsForDay()
    {
        // Arrange
        var referenceDate = DateTime.UtcNow.Date.AddDays(-7); // Use a date we know has data
        var query = new GetBodyMeasurementsByTimePeriodQuery(1, TimePeriod.Day, referenceDate);

        // Get measurements from repository to verify later
        var measurements = await BodyMeasurementRepository.GetByUserIdAndDateRangeAsync(
            1,
            referenceDate,
            referenceDate.AddDays(1).AddSeconds(-1));

        var measurementsList = measurements.ToList();
        measurementsList.Should().HaveCount(1);

        var measurementDtos = measurementsList.Select(m => new BodyMeasurementDto
        {
            Id = m.Id,
            MeasurementDate = m.MeasurementDate,
            WeightKg = m.WeightKg,
            BodyFatPercentage = m.BodyFatPercentage,
            MuscleMassKg = m.MuscleMassKg,
            Bmi = m.Bmi,
            BmiCategory = m.GetBMICategory(),
            Notes = m.Notes,
            CreatedAt = m.CreatedAt
        }).ToList();

        // Setup mapper mock
        MockMapper.Setup(m => m.Map<IEnumerable<BodyMeasurementDto>>(It.IsAny<IEnumerable<BodyMeasurement>>()))
            .Returns(measurementDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Should().HaveCount(1);
        result.Value.First().MeasurementDate.Date.Should().Be(referenceDate.Date);
    }

    [Fact]
    public async Task Handle_ShouldReturnMeasurementsForWeek()
    {
        // Arrange
        var referenceDate = DateTime.UtcNow.Date.AddDays(-5); // Middle of the week
        var query = new GetBodyMeasurementsByTimePeriodQuery(1, TimePeriod.Week, referenceDate);

        // Calculate expected date range
        var diff = (7 + (referenceDate.DayOfWeek - DayOfWeek.Monday)) % 7;
        var startDate = referenceDate.AddDays(-diff);
        var endDate = startDate.AddDays(7).AddSeconds(-1);

        // Get measurements from repository to verify later
        var measurements = await BodyMeasurementRepository.GetByUserIdAndDateRangeAsync(1, startDate, endDate);
        var measurementsList = measurements.ToList();

        var measurementDtos = measurementsList.Select(m => new BodyMeasurementDto
        {
            Id = m.Id,
            MeasurementDate = m.MeasurementDate,
            WeightKg = m.WeightKg,
            BodyFatPercentage = m.BodyFatPercentage,
            MuscleMassKg = m.MuscleMassKg,
            Bmi = m.Bmi,
            BmiCategory = m.GetBMICategory(),
            Notes = m.Notes,
            CreatedAt = m.CreatedAt
        }).ToList();

        // Setup mapper mock
        MockMapper.Setup(m => m.Map<IEnumerable<BodyMeasurementDto>>(It.IsAny<IEnumerable<BodyMeasurement>>()))
            .Returns(measurementDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();

        // Verify all measurements are within the week
        foreach (var measurement in result.Value)
        {
            measurement.MeasurementDate.Should().BeOnOrAfter(startDate);
            measurement.MeasurementDate.Should().BeBefore(endDate.AddSeconds(1));
        }
    }

    [Fact]
    public async Task Handle_ShouldReturnMeasurementsForMonth()
    {
        // Arrange
        var referenceDate = DateTime.UtcNow.Date; // Current date
        var query = new GetBodyMeasurementsByTimePeriodQuery(1, TimePeriod.Month, referenceDate);

        // Calculate expected date range
        var startDate = new DateTime(referenceDate.Year, referenceDate.Month, 1);
        var endDate = startDate.AddMonths(1).AddSeconds(-1);

        // Get measurements from repository to verify later
        var measurements = await BodyMeasurementRepository.GetByUserIdAndDateRangeAsync(1, startDate, endDate);
        var measurementsList = measurements.ToList();

        var measurementDtos = measurementsList.Select(m => new BodyMeasurementDto
        {
            Id = m.Id,
            MeasurementDate = m.MeasurementDate,
            WeightKg = m.WeightKg,
            BodyFatPercentage = m.BodyFatPercentage,
            MuscleMassKg = m.MuscleMassKg,
            Bmi = m.Bmi,
            BmiCategory = m.GetBMICategory(),
            Notes = m.Notes,
            CreatedAt = m.CreatedAt
        }).ToList();

        // Setup mapper mock
        MockMapper.Setup(m => m.Map<IEnumerable<BodyMeasurementDto>>(It.IsAny<IEnumerable<BodyMeasurement>>()))
            .Returns(measurementDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();

        // Verify all measurements are within the month
        foreach (var measurement in result.Value)
        {
            measurement.MeasurementDate.Should().BeOnOrAfter(startDate);
            measurement.MeasurementDate.Should().BeBefore(endDate.AddSeconds(1));
        }
    }

    [Fact]
    public async Task Handle_ShouldReturnMeasurementsForYear()
    {
        // Arrange
        var referenceDate = DateTime.UtcNow.Date; // Current date
        var query = new GetBodyMeasurementsByTimePeriodQuery(1, TimePeriod.Year, referenceDate);

        // Calculate expected date range
        var startDate = new DateTime(referenceDate.Year, 1, 1);
        var endDate = startDate.AddYears(1).AddSeconds(-1);

        // Get measurements from repository to verify later
        var measurements = await BodyMeasurementRepository.GetByUserIdAndDateRangeAsync(1, startDate, endDate);
        var measurementsList = measurements.ToList();

        var measurementDtos = measurementsList.Select(m => new BodyMeasurementDto
        {
            Id = m.Id,
            MeasurementDate = m.MeasurementDate,
            WeightKg = m.WeightKg,
            BodyFatPercentage = m.BodyFatPercentage,
            MuscleMassKg = m.MuscleMassKg,
            Bmi = m.Bmi,
            BmiCategory = m.GetBMICategory(),
            Notes = m.Notes,
            CreatedAt = m.CreatedAt
        }).ToList();

        // Setup mapper mock
        MockMapper.Setup(m => m.Map<IEnumerable<BodyMeasurementDto>>(It.IsAny<IEnumerable<BodyMeasurement>>()))
            .Returns(measurementDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();

        // Verify all measurements are within the year
        foreach (var measurement in result.Value)
        {
            measurement.MeasurementDate.Should().BeOnOrAfter(startDate);
            measurement.MeasurementDate.Should().BeBefore(endDate.AddSeconds(1));
        }
    }

    [Fact]
    public async Task Handle_ShouldReturnEmptyList_WhenNoMeasurementsInPeriod()
    {
        // Arrange
        // Use a date far in the past to ensure no measurements
        var referenceDate = new DateTime(2000, 1, 1);
        var query = new GetBodyMeasurementsByTimePeriodQuery(1, TimePeriod.Day, referenceDate);

        // Setup mapper mock for empty list
        MockMapper.Setup(m => m.Map<IEnumerable<BodyMeasurementDto>>(It.IsAny<IEnumerable<BodyMeasurement>>()))
            .Returns(new List<BodyMeasurementDto>());

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Should().BeEmpty();
    }
}