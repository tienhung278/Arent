using Arent.HealthManagement.Application.Interfaces.Repositories;
using Arent.HealthManagement.Domain.Entities;
using Arent.HealthManagement.Infrastructure.Persistence.Repositories;
using AutoMapper;
using Moq;

namespace Arent.HealthManagement.Application.Tests.Common;

public abstract class BodyMeasurementsTestBase : TestBase
{
    protected readonly IBodyMeasurementRepository BodyMeasurementRepository;
    protected readonly Mock<IMapper> MockMapper;

    protected BodyMeasurementsTestBase()
    {
        // Create and register BodyMeasurementRepository
        BodyMeasurementRepository = new BodyMeasurementRepository(DbContext);

        // Create mock mapper
        MockMapper = new Mock<IMapper>();

        // Seed test data
        SeedBodyMeasurements();
    }

    private void SeedBodyMeasurements()
    {
        // Create test body measurements for user 1
        var user1Measurements = new List<BodyMeasurement>
        {
            new()
            {
                UserId = 1,
                MeasurementDate = DateTime.UtcNow.Date.AddDays(-10),
                WeightKg = 75.5m,
                BodyFatPercentage = 20.5m,
                MuscleMassKg = 35.2m,
                Bmi = 24.8m,
                Notes = "Initial measurement"
            },
            new()
            {
                UserId = 1,
                MeasurementDate = DateTime.UtcNow.Date.AddDays(-7),
                WeightKg = 75.0m,
                BodyFatPercentage = 20.0m,
                MuscleMassKg = 35.5m,
                Bmi = 24.6m,
                Notes = "After one week of diet"
            },
            new()
            {
                UserId = 1,
                MeasurementDate = DateTime.UtcNow.Date.AddDays(-3),
                WeightKg = 74.2m,
                BodyFatPercentage = 19.5m,
                MuscleMassKg = 35.8m,
                Bmi = 24.3m,
                Notes = "Good progress"
            }
        };

        // Create test body measurements for user 2
        var user2Measurements = new List<BodyMeasurement>
        {
            new()
            {
                UserId = 2,
                MeasurementDate = DateTime.UtcNow.Date.AddDays(-15),
                WeightKg = 68.0m,
                BodyFatPercentage = 18.0m,
                MuscleMassKg = 32.5m,
                Bmi = 22.5m,
                Notes = "Initial measurement"
            },
            new()
            {
                UserId = 2,
                MeasurementDate = DateTime.UtcNow.Date.AddDays(-5),
                WeightKg = 69.2m,
                BodyFatPercentage = 17.5m,
                MuscleMassKg = 33.0m,
                Bmi = 22.9m,
                Notes = "After increasing protein intake"
            }
        };

        // Add all measurements to database
        DbContext.Set<BodyMeasurement>().AddRange(user1Measurements);
        DbContext.Set<BodyMeasurement>().AddRange(user2Measurements);
        DbContext.SaveChanges();
    }
}