namespace Arent.HealthManagement.Domain.Common;

public abstract class BaseEntity
{
    protected BaseEntity()
    {
    }

    protected BaseEntity(int id)
    {
        Id = id;
    }

    public int Id { get; private set; }

    public void SetId(int id)
    {
        if (Id == 0)
            Id = id;
    }
}