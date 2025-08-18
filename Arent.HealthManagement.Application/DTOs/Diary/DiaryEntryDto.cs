namespace Arent.HealthManagement.Application.DTOs.Diary;

public class DiaryEntryDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public DateTime EntryDate { get; set; }
    public TimeSpan EntryTime { get; set; }
    public string? Title { get; set; }
    public string? Content { get; set; }
    public string? MoodRating { get; set; }
    public string MoodDescription { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? LastModifiedAt { get; set; }
}