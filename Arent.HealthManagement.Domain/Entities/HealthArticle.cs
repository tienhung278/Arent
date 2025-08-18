using Arent.HealthManagement.Domain.Common;
using Arent.HealthManagement.Domain.Exceptions;

namespace Arent.HealthManagement.Domain.Entities;

public class HealthArticle : AuditableEntity
{
    private string _slug = string.Empty;
    private string _title = string.Empty;

    public int CategoryId { get; set; }

    public string Title
    {
        get => _title;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException("Article title cannot be empty");
            if (value.Length > 300)
                throw new DomainException("Article title cannot exceed 300 characters");
            _title = value;
        }
    }

    public string Slug
    {
        get => _slug;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException("Article slug cannot be empty");
            _slug = value.ToLowerInvariant();
        }
    }

    public string? Excerpt { get; set; }
    public string? Content { get; set; }
    public string? FeaturedImageUrl { get; set; }
    public string? Author { get; set; }
    public string[]? Tags { get; set; }
    public DateTime? PublishedAt { get; set; }
    public bool IsPublished { get; set; }
    public int ViewCount { get; set; }

    // Navigation properties
    public HealthCategory Category { get; set; } = null!;
    public ICollection<UserArticleFavorite> UserFavorites { get; set; } = new List<UserArticleFavorite>();

    public void Publish()
    {
        if (string.IsNullOrWhiteSpace(Content))
            throw new DomainException("Cannot publish article without content");

        IsPublished = true;
        PublishedAt = DateTime.UtcNow;
    }

    public void Unpublish()
    {
        IsPublished = false;
        PublishedAt = null;
    }

    public void IncrementViewCount()
    {
        ViewCount++;
    }

    public bool IsVisible()
    {
        return IsPublished && PublishedAt.HasValue && PublishedAt <= DateTime.UtcNow;
    }
}