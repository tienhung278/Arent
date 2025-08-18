namespace Arent.HealthManagement.Application.DTOs.BodyMeasurements;

public class BodyMeasurementDto
{
    public int Id { get; set; }
    public DateTime MeasurementDate { get; set; }
    public decimal? WeightKg { get; set; }
    public decimal? BodyFatPercentage { get; set; }
    public decimal? MuscleMassKg { get; set; }
    public decimal? Bmi { get; set; }
    public string? BmiCategory { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}