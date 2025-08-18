namespace Arent.HealthManagement.Application.DTOs.DailyAchievements;

public class DailyAchievementDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public DateTime AchievementDate { get; set; }
    public int TargetCalories { get; set; }
    public int ConsumedCalories { get; set; }
    public int BurnedCalories { get; set; }
    public int NetCalories { get; set; }
    public decimal? AchievementRate { get; set; }
    public string AchievementLevel { get; set; } = string.Empty;
    public int MealsLogged { get; set; }
    public int ExercisesLogged { get; set; }
    public bool WeightLogged { get; set; }
    public DateTime UpdatedAt { get; set; }
}