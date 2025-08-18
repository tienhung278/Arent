using Arent.HealthManagement.Application.DTOs.Diary;
using Arent.HealthManagement.Application.Tests.Common;
using Arent.HealthManagement.Application.UseCases.Diary.Queries.GetDiaryEntriesByDate;
using Arent.HealthManagement.Domain.Entities;
using AutoMapper;
using FluentAssertions;
using Moq;

namespace Arent.HealthManagement.Application.Tests.UseCases.Diary.Queries.GetDiaryEntriesByDate;

public class GetDiaryEntriesByDateQueryHandlerTests : DiaryTestBase
{
    private readonly GetDiaryEntriesByDateQueryHandler _handler;
    private readonly Mock<IMapper> _mockMapper;

    public GetDiaryEntriesByDateQueryHandlerTests()
    {
        _mockMapper = new Mock<IMapper>();
        _handler = new GetDiaryEntriesByDateQueryHandler(
            DiaryRepository,
            _mockMapper.Object);
    }

    [Fact]
    public async Task Handle_WithValidUserIdAndDate_ShouldReturnDiaryEntries()
    {
        // Arrange
        var userId = 1;
        var date = DateTime.Today;
        var query = new GetDiaryEntriesByDateQuery(userId, date);

        // Get the expected diary entries from the repository
        var diaryEntries = await DiaryRepository.FindAsync(d =>
            d.UserId == userId &&
            d.EntryDate.Date == date.Date);

        // Create expected DTOs
        var expectedDtos = diaryEntries.Select(d => new DiaryEntryDto
        {
            Id = d.Id,
            UserId = d.UserId,
            EntryDate = d.EntryDate,
            EntryTime = d.EntryTime,
            Title = d.Title,
            Content = d.Content,
            MoodRating = d.MoodRating?.ToString(),
            MoodDescription = d.GetMoodDescription(),
            CreatedAt = d.CreatedAt,
            LastModifiedAt = d.UpdatedAt
        }).ToList();

        // Setup mapper to return the expected DTOs
        _mockMapper.Setup(m => m.Map<IEnumerable<DiaryEntryDto>>(It.IsAny<IEnumerable<DiaryEntry>>()))
            .Returns(expectedDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Should().HaveCount(2); // Two entries for user 1 on the current date
        result.Value.All(d => d.UserId == userId).Should().BeTrue();
        result.Value.All(d => d.EntryDate.Date == date.Date).Should().BeTrue();
    }

    [Fact]
    public async Task Handle_WithDifferentDate_ShouldReturnCorrectEntries()
    {
        // Arrange
        var userId = 1;
        var date = DateTime.Today.AddDays(-1); // Previous day
        var query = new GetDiaryEntriesByDateQuery(userId, date);

        // Get the expected diary entries from the repository
        var diaryEntries = await DiaryRepository.FindAsync(d =>
            d.UserId == userId &&
            d.EntryDate.Date == date.Date);

        // Create expected DTOs
        var expectedDtos = diaryEntries.Select(d => new DiaryEntryDto
        {
            Id = d.Id,
            UserId = d.UserId,
            EntryDate = d.EntryDate,
            EntryTime = d.EntryTime,
            Title = d.Title,
            Content = d.Content,
            MoodRating = d.MoodRating?.ToString(),
            MoodDescription = d.GetMoodDescription(),
            CreatedAt = d.CreatedAt,
            LastModifiedAt = d.UpdatedAt
        }).ToList();

        // Setup mapper to return the expected DTOs
        _mockMapper.Setup(m => m.Map<IEnumerable<DiaryEntryDto>>(It.IsAny<IEnumerable<DiaryEntry>>()))
            .Returns(expectedDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Should().HaveCount(1); // One entry for user 1 on the previous day
        result.Value.All(d => d.UserId == userId).Should().BeTrue();
        result.Value.All(d => d.EntryDate.Date == date.Date).Should().BeTrue();
        result.Value.First().Title.Should().Be("Previous Day Entry");
    }

    [Fact]
    public async Task Handle_WithDifferentUser_ShouldReturnCorrectEntries()
    {
        // Arrange
        var userId = 2;
        var date = DateTime.Today;
        var query = new GetDiaryEntriesByDateQuery(userId, date);

        // Get the expected diary entries from the repository
        var diaryEntries = await DiaryRepository.FindAsync(d =>
            d.UserId == userId &&
            d.EntryDate.Date == date.Date);

        // Create expected DTOs
        var expectedDtos = diaryEntries.Select(d => new DiaryEntryDto
        {
            Id = d.Id,
            UserId = d.UserId,
            EntryDate = d.EntryDate,
            EntryTime = d.EntryTime,
            Title = d.Title,
            Content = d.Content,
            MoodRating = d.MoodRating?.ToString(),
            MoodDescription = d.GetMoodDescription(),
            CreatedAt = d.CreatedAt,
            LastModifiedAt = d.UpdatedAt
        }).ToList();

        // Setup mapper to return the expected DTOs
        _mockMapper.Setup(m => m.Map<IEnumerable<DiaryEntryDto>>(It.IsAny<IEnumerable<DiaryEntry>>()))
            .Returns(expectedDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Should().HaveCount(1); // One entry for user 2 on the current date
        result.Value.All(d => d.UserId == userId).Should().BeTrue();
        result.Value.All(d => d.EntryDate.Date == date.Date).Should().BeTrue();
        result.Value.First().Title.Should().Be("User 2 Entry");
    }

    [Fact]
    public async Task Handle_WithNoEntries_ShouldReturnEmptyList()
    {
        // Arrange
        var userId = 999; // Non-existent user
        var date = DateTime.Today;
        var query = new GetDiaryEntriesByDateQuery(userId, date);

        // Setup mapper to return an empty list
        _mockMapper.Setup(m => m.Map<IEnumerable<DiaryEntryDto>>(It.IsAny<IEnumerable<DiaryEntry>>()))
            .Returns(new List<DiaryEntryDto>());

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Should().BeEmpty();
    }
}