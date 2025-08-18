using Arent.HealthManagement.Domain.Common;
using Arent.HealthManagement.Domain.Enums;
using Arent.HealthManagement.Domain.Exceptions;

namespace Arent.HealthManagement.Domain.Entities;

public class DiaryEntry : AuditableEntity
{
    private string? _content;
    private string? _title;

    public int UserId { get; set; }
    public DateTime EntryDate { get; set; }
    public TimeSpan EntryTime { get; set; } = TimeSpan.FromHours(DateTime.Now.Hour);

    public string? Title
    {
        get => _title;
        set
        {
            if (!string.IsNullOrEmpty(value) && value.Length > 200)
                throw new DomainException("Diary title cannot exceed 200 characters");
            _title = value;
        }
    }

    public string? Content
    {
        get => _content;
        set
        {
            if (!string.IsNullOrEmpty(value) && value.Length > 10000)
                throw new DomainException("Diary content cannot exceed 10,000 characters");
            _content = value;
        }
    }

    public MoodRating? MoodRating { get; set; }

    // Navigation property
    public User User { get; set; } = null!;

    public bool IsEmpty()
    {
        return string.IsNullOrWhiteSpace(Title) && string.IsNullOrWhiteSpace(Content);
    }

    public string GetMoodDescription()
    {
        return MoodRating?.ToString() ?? "Not specified";
    }
}