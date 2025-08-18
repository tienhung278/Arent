using Arent.HealthManagement.Application.Interfaces;
using Arent.HealthManagement.Application.Interfaces.Repositories;
using Arent.HealthManagement.Application.Interfaces.Services;
using Arent.HealthManagement.Infrastructure.Common.Settings;
using Arent.HealthManagement.Infrastructure.Persistence;
using Arent.HealthManagement.Infrastructure.Persistence.Repositories;
using Arent.HealthManagement.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Arent.HealthManagement.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        // Register JwtSettings - Fixed: Use Bind method
        services.Configure<JwtSettings>(options =>
            configuration.GetSection("JwtSettings").Bind(options));

        // Register Services
        services.AddScoped<IAuthService, AuthService>();

        // Register Repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserSessionRepository, UserSessionRepository>();
        services.AddScoped<IDailyAchievementRepository, DailyAchievementRepository>();
        services.AddScoped<IBodyMeasurementRepository, BodyMeasurementRepository>();
        services.AddScoped<IMealRepository, MealRepository>();
        services.AddScoped<IMealCategoryRepository, MealCategoryRepository>();
        services.AddScoped<IDiaryRepository, DiaryRepository>();
        services.AddScoped<IExerciseRepository, ExerciseRepository>();
        services.AddScoped<IHealthArticleRepository, HealthArticleRepository>();
        services.AddScoped<IUserArticleFavoriteRepository, UserArticleFavoriteRepository>();

        // Register UnitOfWork
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }

    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        // Add DbContext with PostgreSQL
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly("Arent.HealthManagement.Infrastructure")));

        return services;
    }
}