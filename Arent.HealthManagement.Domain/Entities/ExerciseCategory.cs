using Arent.HealthManagement.Domain.Common;

namespace Arent.HealthManagement.Domain.Entities;

public class ExerciseCategory : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public decimal CaloriesPerMinute { get; set; } = 5.0m;

    // Navigation properties
    public ICollection<Exercise> Exercises { get; set; } = new List<Exercise>();
}