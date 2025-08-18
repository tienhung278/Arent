using Arent.HealthManagement.Application.Interfaces;
using Arent.HealthManagement.Application.Interfaces.Repositories;
using Arent.HealthManagement.Application.Interfaces.Services;
using Arent.HealthManagement.Domain.Entities;
using Arent.HealthManagement.Infrastructure.Persistence;
using Arent.HealthManagement.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Arent.HealthManagement.Application.Tests.Common;

public abstract class TestBase
{
    protected readonly ApplicationDbContext DbContext;
    protected readonly Mock<IAuthService> MockAuthService;
    protected readonly IUnitOfWork UnitOfWork;
    protected readonly IUserRepository UserRepository;

    protected TestBase()
    {
        // Create a new service collection
        var services = new ServiceCollection();

        // Configure the in-memory database
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseInMemoryDatabase($"HealthManagementTestDb_{Guid.NewGuid()}"));

        // Add repositories and unit of work
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Build the service provider
        var serviceProvider = services.BuildServiceProvider();

        // Get the database context
        DbContext = serviceProvider.GetRequiredService<ApplicationDbContext>();

        // Get repositories and unit of work
        UserRepository = serviceProvider.GetRequiredService<IUserRepository>();
        UnitOfWork = serviceProvider.GetRequiredService<IUnitOfWork>();

        // Create mock for auth service
        MockAuthService = new Mock<IAuthService>();

        // Seed the database with test data
        SeedDatabase();
    }

    private void SeedDatabase()
    {
        // Add test users
        var user1 = new User("test1@example.com", "Test User 1", "password-hash-1");
        user1.SetId(1);

        var user2 = new User("test2@example.com", "Test User 2", "password-hash-2");
        user2.SetId(2);

        // Add sessions to user1
        var session1 = new UserSession("refresh-token-1", DateTime.UtcNow.AddDays(7));
        var session2 = new UserSession("refresh-token-2", DateTime.UtcNow.AddDays(7));
        user1.AddSession(session1);
        user1.AddSession(session2);

        // Add expired session to user2
        var expiredSession = new UserSession("expired-token", DateTime.UtcNow.AddDays(-1));
        user2.AddSession(expiredSession);

        // Add users to database
        DbContext.Users.Add(user1);
        DbContext.Users.Add(user2);

        // Save changes
        DbContext.SaveChanges();
    }
}