using Arent.HealthManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Arent.HealthManagement.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<UserProfile> UserProfiles { get; set; } = null!;
    public DbSet<UserSession> UserSessions { get; set; } = null!;
    public DbSet<BodyMeasurement> BodyMeasurements { get; set; } = null!;
    public DbSet<Meal> Meals { get; set; } = null!;
    public DbSet<MealCategory> MealCategories { get; set; } = null!;
    public DbSet<Exercise> Exercises { get; set; } = null!;
    public DbSet<ExerciseCategory> ExerciseCategories { get; set; } = null!;
    public DbSet<DailyAchievement> DailyAchievements { get; set; } = null!;
    public DbSet<DiaryEntry> DiaryEntries { get; set; } = null!;
    public DbSet<HealthArticle> HealthArticles { get; set; } = null!;
    public DbSet<HealthCategory> HealthCategories { get; set; } = null!;
    public DbSet<UserArticleFavorite> UserArticleFavorites { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure relationships
        modelBuilder.Entity<User>()
            .HasOne(u => u.Profile)
            .WithOne(p => p.User)
            .HasForeignKey<UserProfile>(p => p.UserId);

        modelBuilder.Entity<User>()
            .HasMany(u => u.Sessions)
            .WithOne(s => s.User)
            .HasForeignKey(s => s.UserId);

        modelBuilder.Entity<User>()
            .HasMany(u => u.BodyMeasurements)
            .WithOne(b => b.User)
            .HasForeignKey(b => b.UserId);

        modelBuilder.Entity<User>()
            .HasMany(u => u.Meals)
            .WithOne(m => m.User)
            .HasForeignKey(m => m.UserId);

        modelBuilder.Entity<User>()
            .HasMany(u => u.Exercises)
            .WithOne(e => e.User)
            .HasForeignKey(e => e.UserId);

        modelBuilder.Entity<User>()
            .HasMany(u => u.DailyAchievements)
            .WithOne(d => d.User)
            .HasForeignKey(d => d.UserId);

        modelBuilder.Entity<User>()
            .HasMany(u => u.DiaryEntries)
            .WithOne(d => d.User)
            .HasForeignKey(d => d.UserId);

        modelBuilder.Entity<Meal>()
            .HasOne(m => m.Category)
            .WithMany(c => c.Meals)
            .HasForeignKey(m => m.CategoryId);

        modelBuilder.Entity<Exercise>()
            .HasOne(e => e.Category)
            .WithMany(c => c.Exercises)
            .HasForeignKey(e => e.CategoryId);

        modelBuilder.Entity<HealthArticle>()
            .HasOne(a => a.Category)
            .WithMany(c => c.Articles)
            .HasForeignKey(a => a.CategoryId);

        modelBuilder.Entity<UserArticleFavorite>()
            .HasKey(f => new { f.UserId, f.ArticleId });

        modelBuilder.Entity<UserArticleFavorite>()
            .HasOne(f => f.User)
            .WithMany(u => u.ArticleFavorites)
            .HasForeignKey(f => f.UserId);

        modelBuilder.Entity<UserArticleFavorite>()
            .HasOne(f => f.Article)
            .WithMany(a => a.UserFavorites)
            .HasForeignKey(f => f.ArticleId);
    }
}