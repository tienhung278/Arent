using Arent.HealthManagement.Application.Interfaces.Repositories;
using Arent.HealthManagement.Domain.Entities;
using Arent.HealthManagement.Domain.Enums;
using Arent.HealthManagement.Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Arent.HealthManagement.Application.Tests.Common;

public abstract class DiaryTestBase : TestBase
{
    protected readonly IDiaryRepository DiaryRepository;

    protected DiaryTestBase()
    {
        // Add DiaryRepository to services
        var services = new ServiceCollection();
        services.AddScoped<IDiaryRepository, DiaryRepository>();
        services.AddScoped(provider => DbContext);

        var serviceProvider = services.BuildServiceProvider();

        // Get the DiaryRepository
        DiaryRepository = new DiaryRepository(DbContext);

        // Seed diary entries
        SeedDiaryEntries();
    }

    private void SeedDiaryEntries()
    {
        // Create diary entries for user 1
        var user1DiaryEntry1 = new DiaryEntry
        {
            UserId = 1,
            EntryDate = DateTime.Today,
            EntryTime = TimeSpan.FromHours(9),
            Title = "Morning Entry",
            Content = "This is a test diary entry for the morning.",
            MoodRating = MoodRating.Good
        };

        var user1DiaryEntry2 = new DiaryEntry
        {
            UserId = 1,
            EntryDate = DateTime.Today,
            EntryTime = TimeSpan.FromHours(18),
            Title = "Evening Entry",
            Content = "This is a test diary entry for the evening.",
            MoodRating = MoodRating.Neutral
        };

        var user1PreviousDayEntry = new DiaryEntry
        {
            UserId = 1,
            EntryDate = DateTime.Today.AddDays(-1),
            EntryTime = TimeSpan.FromHours(12),
            Title = "Previous Day Entry",
            Content = "This is a test diary entry from yesterday.",
            MoodRating = MoodRating.Bad
        };

        // Create diary entry for user 2
        var user2DiaryEntry = new DiaryEntry
        {
            UserId = 2,
            EntryDate = DateTime.Today,
            EntryTime = TimeSpan.FromHours(14),
            Title = "User 2 Entry",
            Content = "This is a test diary entry for user 2.",
            MoodRating = MoodRating.VeryGood
        };

        // Add entries to database
        DbContext.Add(user1DiaryEntry1);
        DbContext.Add(user1DiaryEntry2);
        DbContext.Add(user1PreviousDayEntry);
        DbContext.Add(user2DiaryEntry);

        // Save changes
        DbContext.SaveChanges();
    }
}