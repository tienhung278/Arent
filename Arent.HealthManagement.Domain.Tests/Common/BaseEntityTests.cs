using Arent.HealthManagement.Domain.Common;
using FluentAssertions;

namespace Arent.HealthManagement.Domain.Tests.Common;

public class BaseEntityTests
{
    [Fact]
    public void Id_ShouldBeSettable()
    {
        // Arrange
        var entity = new TestBaseEntity();
        const int expectedId = 42;

        // Act
        entity.SetId(expectedId);

        // Assert
        entity.Id.Should().Be(expectedId);
    }

    // Concrete implementation of BaseEntity for testing
    private class TestBaseEntity : BaseEntity
    {
    }
}