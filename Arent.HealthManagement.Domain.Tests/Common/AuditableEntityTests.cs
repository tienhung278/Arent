using Arent.HealthManagement.Domain.Common;
using FluentAssertions;

namespace Arent.HealthManagement.Domain.Tests.Common;

public class AuditableEntityTests
{
    [Fact]
    public void AuditableEntity_ShouldInheritFromBaseEntity()
    {
        // Arrange & Act
        var entity = new TestAuditableEntity();

        // Assert
        entity.Should().BeAssignableTo<BaseEntity>();
    }

    [Fact]
    public void CreatedAt_ShouldBeSettable()
    {
        // Arrange
        var entity = new TestAuditableEntity();
        var expectedDate = new DateTime(2025, 8, 2);

        // Act
        entity.CreatedAt = expectedDate;

        // Assert
        entity.CreatedAt.Should().Be(expectedDate);
    }

    [Fact]
    public void UpdatedAt_ShouldBeSettable()
    {
        // Arrange
        var entity = new TestAuditableEntity();
        var expectedDate = new DateTime(2025, 8, 2);

        // Act
        entity.UpdatedAt = expectedDate;

        // Assert
        entity.UpdatedAt.Should().Be(expectedDate);
    }

    // Concrete implementation of AuditableEntity for testing
    private class TestAuditableEntity : AuditableEntity
    {
    }
}