using System.Net.Http.Json;
using System.Text.Json;
using Arent.HealthManagement.Application.DTOs.BodyMeasurements;
using Arent.HealthManagement.Domain.Entities;
using Arent.HealthManagement.WebApi.Tests.Common;

namespace Arent.HealthManagement.WebApi.Tests.Controllers;

public class BodyMeasurementsControllerTests : WebApiTestBase
{
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    [Fact]
    public async Task GetByTimePeriod_ReturnsCorrectMeasurements()
    {
        // Arrange
        var userId = 1;
        var period = "Month";

        // Seed a body measurement
        var measurement = new BodyMeasurement
        {
            UserId = userId,
            MeasurementDate = DateTime.UtcNow.Date,
            WeightKg = 75.5m,
            BodyFatPercentage = 20.5m,
            MuscleMassKg = 60.2m,
            Notes = "Test measurement"
        };

        await DbContext.BodyMeasurements.AddAsync(measurement);
        await DbContext.SaveChangesAsync();

        // Act
        var response = await TestClient.GetAsync($"/api/BodyMeasurements/period/{period}");

        // Assert
        response.EnsureSuccessStatusCode();
        var measurements = await response.Content.ReadFromJsonAsync<List<BodyMeasurementDto>>();

        Assert.NotNull(measurements);
        Assert.Single(measurements);
        Assert.Equal(measurement.Id, measurements[0].Id);
        Assert.Equal(measurement.MeasurementDate, measurements[0].MeasurementDate);
        Assert.Equal(measurement.WeightKg, measurements[0].WeightKg);
        Assert.Equal(measurement.BodyFatPercentage, measurements[0].BodyFatPercentage);
        Assert.Equal(measurement.MuscleMassKg, measurements[0].MuscleMassKg);
        Assert.Equal(measurement.Notes, measurements[0].Notes);
    }
}