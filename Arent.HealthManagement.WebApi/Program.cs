using Arent.HealthManagement.Application.Extensions;
using Arent.HealthManagement.Infrastructure.Extensions;
using Arent.HealthManagement.Infrastructure.Persistence;
using Arent.HealthManagement.WebApi.Extensions;
using Microsoft.EntityFrameworkCore;

// Make the Program class public and partial for testing
public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        // Add controllers
        builder.Services.AddControllers();

        // Add Application services
        builder.Services.AddApplication();

        // Add Infrastructure services
        builder.Services.AddInfrastructureServices(builder.Configuration);

        // Add JWT Authentication
        builder.Services.AddJwtAuthentication(builder.Configuration);

        // Add DbContext with PostgreSQL only if not in a test environment
        // This allows tests to register their own database provider
        var isTestEnvironment = builder.Environment.EnvironmentName == "Test" ||
                                AppDomain.CurrentDomain.GetAssemblies()
                                    .Any(a => a.FullName?.Contains("HealthManagement.WebApi.Tests") == true);

        if (!isTestEnvironment) builder.Services.AddPersistence(builder.Configuration);

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();

            // Apply migrations in development environment, but not in test environment
            if (!isTestEnvironment)
                using (var scope = app.Services.CreateScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    dbContext.Database.Migrate();
                }
        }

        app.UseHttpsRedirection();

        // Add authentication and authorization middleware
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}