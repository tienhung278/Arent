using Arent.HealthManagement.Domain.Common;

namespace Arent.HealthManagement.Domain.Entities;

public class UserArticleFavorite : AuditableEntity
{
    public int UserId { get; set; }
    public int ArticleId { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
    public HealthArticle Article { get; set; } = null!;
}