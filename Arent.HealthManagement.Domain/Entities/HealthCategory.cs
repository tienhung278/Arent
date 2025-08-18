using Arent.HealthManagement.Domain.Common;
using Arent.HealthManagement.Domain.Exceptions;

namespace Arent.HealthManagement.Domain.Entities;

public class HealthCategory : AuditableEntity
{
    private string _name = string.Empty;
    private string _slug = string.Empty;

    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException("Category name cannot be empty");
            _name = value;
        }
    }

    public string Slug
    {
        get => _slug;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException("Category slug cannot be empty");
            _slug = value.ToLowerInvariant();
        }
    }

    public string? Description { get; set; }
    public int DisplayOrder { get; set; }

    // Navigation properties
    public ICollection<HealthArticle> Articles { get; set; } = new List<HealthArticle>();
}