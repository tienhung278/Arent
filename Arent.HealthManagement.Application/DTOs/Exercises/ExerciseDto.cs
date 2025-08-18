namespace Arent.HealthManagement.Application.DTOs.Exercises;

public class ExerciseDto
{
    public int Id { get; set; }
    public DateTime ExerciseDate { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public int? CaloriesBurned { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}