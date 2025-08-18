using Arent.HealthManagement.Domain.Common;
using Arent.HealthManagement.Domain.Exceptions;
using Arent.HealthManagement.Domain.ValueObjects;

namespace Arent.HealthManagement.Domain.Entities;

public class User : AuditableEntity
{
    private string _email = string.Empty;
    private string _passwordHash = string.Empty;
    private string _username = string.Empty;

    // Parameterless constructor for EF Core
    public User()
    {
    }

    // Constructor with parameters
    public User(string email, string username, string passwordHash)
    {
        Email = email; // This will use the Email setter which validates the email
        Username = username; // This will use the Username setter which validates the username
        SetPassword(passwordHash); // This will use the SetPassword method which validates the password hash
    }

    public string Email
    {
        get => _email;
        set => _email = new Email(value).Value;
    }

    public string PasswordHash
    {
        get => _passwordHash;
        set => _passwordHash = value ?? throw new ArgumentNullException(nameof(value), "Password hash cannot be null");
    }

    public string Username
    {
        get => _username;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException("Username cannot be empty");
            if (value.Length < 3)
                throw new DomainException("Username must be at least 3 characters");
            if (value.Length > 50)
                throw new DomainException("Username cannot exceed 50 characters");
            _username = value;
        }
    }

    public bool EmailVerified { get; set; } = false;
    public DateTime? EmailVerifiedAt { get; set; }

    // Navigation properties
    public UserProfile? Profile { get; set; }
    public ICollection<BodyMeasurement> BodyMeasurements { get; set; } = new List<BodyMeasurement>();
    public ICollection<Meal> Meals { get; set; } = new List<Meal>();
    public ICollection<Exercise> Exercises { get; set; } = new List<Exercise>();
    public ICollection<DailyAchievement> DailyAchievements { get; set; } = new List<DailyAchievement>();
    public ICollection<DiaryEntry> DiaryEntries { get; set; } = new List<DiaryEntry>();
    public ICollection<UserSession> Sessions { get; set; } = new List<UserSession>();
    public ICollection<UserArticleFavorite> ArticleFavorites { get; set; } = new List<UserArticleFavorite>();

    public void SetPassword(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("Password hash cannot be empty");

        PasswordHash = passwordHash;
    }

    // Add session management methods
    public void AddSession(UserSession session)
    {
        Sessions.Add(session);
    }
}