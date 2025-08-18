using Arent.HealthManagement.Domain.Interfaces;

namespace Arent.HealthManagement.Domain.Common;

public abstract class AuditableEntity : BaseEntity, IAuditableEntity
{
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}