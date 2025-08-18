using Arent.HealthManagement.Domain.Common;
using Arent.HealthManagement.Domain.Exceptions;

namespace Arent.HealthManagement.Domain.Entities;

public class UserSession : AuditableEntity
{
    private string _deviceInfo = string.Empty;
    private string _refreshToken = string.Empty;
    private string _sessionToken = string.Empty;

    // Parameterless constructor
    public UserSession()
    {
    }

    // Constructor for refresh token and expiration date
    public UserSession(string refreshToken, DateTime expiresAt)
    {
        RefreshToken = refreshToken;
        ExpiresAt = expiresAt;
    }

    public int UserId { get; set; }

    public string SessionToken
    {
        get => _sessionToken;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException("Session token cannot be empty");
            _sessionToken = value;
        }
    }

    public string RefreshToken
    {
        get => _refreshToken;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException("Refresh token cannot be empty");
            _refreshToken = value;
        }
    }

    public string DeviceInfo
    {
        get => _deviceInfo;
        set => _deviceInfo = value ?? string.Empty;
    }

    public DateTime ExpiresAt { get; set; }

    // Navigation property
    public User User { get; set; } = null!;

    public bool IsExpired()
    {
        return DateTime.UtcNow > ExpiresAt;
    }

    public bool IsValid()
    {
        return !IsExpired() && !string.IsNullOrEmpty(SessionToken);
    }

    public void ExtendSession(TimeSpan duration)
    {
        ExpiresAt = DateTime.UtcNow.Add(duration);
    }
}