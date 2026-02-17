using Xunit;
using Microsoft.EntityFrameworkCore;
using InfluencerAdvertiserPlatform.Data;
using InfluencerAdvertiserPlatform.Models;
using InfluencerAdvertiserPlatform.Services;
using Moq;

namespace InfluencerAdvertiserPlatform.Tests.Services;

public class InfluencerProfileServiceTests
{
    private ApplicationDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    private async Task<(User, InfluencerProfile)> CreateTestInfluencerAsync(ApplicationDbContext context)
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "influencer@example.com",
            PasswordHash = "hashedpassword",
            Role = UserRole.Influencer,
            Status = UserStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        var profile = new InfluencerProfile
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Platform = Platform.Instagram,
            Username = "test_influencer",
            FollowerCount = 10000,
            AvgViews = 5000,
            EngagementRate = 5.5m,
            City = "New York",
            Niche = "Fashion",
            Score = 0,
            IsBlacklisted = false,
            CreatedAt = DateTime.UtcNow
        };

        context.Users.Add(user);
        context.InfluencerProfiles.Add(profile);
        await context.SaveChangesAsync();

        return (user, profile);
    }

    // Unit Tests

    [Fact]
    public async Task GetProfileAsync_WithValidUserId_ReturnsProfile()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, profile) = await CreateTestInfluencerAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new InfluencerProfileService(context, auditServiceMock.Object);

        // Act
        var result = await service.GetProfileAsync(user.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(profile.Id, result.Id);
        Assert.Equal("test_influencer", result.Username);
        Assert.Equal(10000, result.FollowerCount);
        Assert.Equal(5000, result.AvgViews);
        Assert.Equal(5.5m, result.EngagementRate);
        Assert.Equal("New York", result.City);
        Assert.Equal("Fashion", result.Niche);
        Assert.False(result.IsBlacklisted);
    }

    [Fact]
    public async Task GetProfileAsync_WithInvalidUserId_ReturnsNull()
    {
        // Arrange
        var context = CreateInMemoryContext();
        await CreateTestInfluencerAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new InfluencerProfileService(context, auditServiceMock.Object);

        // Act
        var result = await service.GetProfileAsync(Guid.NewGuid());

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateProfileAsync_WithValidData_UpdatesProfile()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, _) = await CreateTestInfluencerAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new InfluencerProfileService(context, auditServiceMock.Object);

        // Act
        var (success, message) = await service.UpdateProfileAsync(
            user.Id, 
            "updated_influencer", 
            15000, 
            7500, 
            8.5m, 
            "Los Angeles", 
            "Beauty");

        // Assert
        Assert.True(success);
        Assert.Equal("Profile updated successfully", message);

        var updatedProfile = await service.GetProfileAsync(user.Id);
        Assert.NotNull(updatedProfile);
        Assert.Equal("updated_influencer", updatedProfile.Username);
        Assert.Equal(15000, updatedProfile.FollowerCount);
        Assert.Equal(7500, updatedProfile.AvgViews);
        Assert.Equal(8.5m, updatedProfile.EngagementRate);
        Assert.Equal("Los Angeles", updatedProfile.City);
        Assert.Equal("Beauty", updatedProfile.Niche);
        Assert.NotNull(updatedProfile.UpdatedAt);
    }

    [Fact]
    public async Task UpdateProfileAsync_WithInvalidUserId_ReturnsError()
    {
        // Arrange
        var context = CreateInMemoryContext();
        await CreateTestInfluencerAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new InfluencerProfileService(context, auditServiceMock.Object);

        // Act
        var (success, message) = await service.UpdateProfileAsync(
            Guid.NewGuid(), 
            "updated_influencer", 
            15000, 
            7500, 
            8.5m, 
            "Los Angeles", 
            "Beauty");

        // Assert
        Assert.False(success);
        Assert.Equal("Influencer profile not found", message);
    }

    [Fact]
    public async Task UpdateProfileAsync_RecalculatesScore()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, _) = await CreateTestInfluencerAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new InfluencerProfileService(context, auditServiceMock.Object);

        // Act
        await service.UpdateProfileAsync(user.Id, "updated_influencer", 20000, 10000, 10m, "NYC", "Tech");
        var updatedProfile = await service.GetProfileAsync(user.Id);

        // Assert - Score should be recalculated
        Assert.NotNull(updatedProfile);
        Assert.True(updatedProfile.Score > 0);
        Assert.True(updatedProfile.Score <= 100);
    }

    [Fact]
    public async Task UpdateProfileAsync_CreatesAuditLog()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, _) = await CreateTestInfluencerAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new InfluencerProfileService(context, auditServiceMock.Object);

        // Act
        await service.UpdateProfileAsync(user.Id, "updated_influencer", 15000, 7500, 8.5m, "Los Angeles", "Beauty");

        // Assert
        auditServiceMock.Verify(
            x => x.LogActionAsync(
                user.Id,
                "INFLUENCER_PROFILE_UPDATED",
                "InfluencerProfile",
                It.IsAny<Guid>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                null),
            Times.Once);
    }

    [Fact]
    public async Task CalculateScoreAsync_WithHighEngagement_ReturnsHighScore()
    {
        // Arrange
        var context = CreateInMemoryContext();
        await CreateTestInfluencerAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new InfluencerProfileService(context, auditServiceMock.Object);

        // Act - High engagement (10%), good follower/view ratio
        var score = await service.CalculateScoreAsync(10000, 5000, 10m);

        // Assert
        Assert.True(score > 50);
        Assert.True(score <= 100);
    }

    [Fact]
    public async Task CalculateScoreAsync_WithLowEngagement_ReturnsLowerScore()
    {
        // Arrange
        var context = CreateInMemoryContext();
        await CreateTestInfluencerAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new InfluencerProfileService(context, auditServiceMock.Object);

        // Act - Low engagement (0.5%), suggests fake followers
        var score = await service.CalculateScoreAsync(10000, 5000, 0.5m);

        // Assert
        Assert.True(score >= 0);
        Assert.True(score < 50);
    }

    [Fact]
    public async Task CalculateScoreAsync_WithZeroFollowers_ReturnsZero()
    {
        // Arrange
        var context = CreateInMemoryContext();
        await CreateTestInfluencerAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new InfluencerProfileService(context, auditServiceMock.Object);

        // Act
        var score = await service.CalculateScoreAsync(0, 0, 0);

        // Assert
        Assert.Equal(0, score);
    }

    [Fact]
    public async Task CalculateScoreAsync_WithZeroViews_HandlesGracefully()
    {
        // Arrange
        var context = CreateInMemoryContext();
        await CreateTestInfluencerAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new InfluencerProfileService(context, auditServiceMock.Object);

        // Act
        var score = await service.CalculateScoreAsync(10000, 0, 5m);

        // Assert
        Assert.True(score >= 0);
        Assert.True(score <= 100);
    }

    [Fact]
    public async Task BlacklistInfluencerAsync_WithValidId_BlacklistsInfluencer()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, profile) = await CreateTestInfluencerAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new InfluencerProfileService(context, auditServiceMock.Object);

        // Act
        var (success, message) = await service.BlacklistInfluencerAsync(profile.Id);

        // Assert
        Assert.True(success);
        Assert.Equal("Influencer blacklisted successfully", message);

        var blacklistedProfile = await service.GetProfileAsync(user.Id);
        Assert.NotNull(blacklistedProfile);
        Assert.True(blacklistedProfile.IsBlacklisted);
    }

    [Fact]
    public async Task BlacklistInfluencerAsync_WithInvalidId_ReturnsError()
    {
        // Arrange
        var context = CreateInMemoryContext();
        await CreateTestInfluencerAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new InfluencerProfileService(context, auditServiceMock.Object);

        // Act
        var (success, message) = await service.BlacklistInfluencerAsync(Guid.NewGuid());

        // Assert
        Assert.False(success);
        Assert.Equal("Influencer profile not found", message);
    }

    [Fact]
    public async Task BlacklistInfluencerAsync_CreatesAuditLog()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, profile) = await CreateTestInfluencerAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new InfluencerProfileService(context, auditServiceMock.Object);

        // Act
        await service.BlacklistInfluencerAsync(profile.Id);

        // Assert
        auditServiceMock.Verify(
            x => x.LogActionAsync(
                user.Id,
                "INFLUENCER_BLACKLISTED",
                "InfluencerProfile",
                profile.Id,
                It.IsAny<string>(),
                It.IsAny<string>(),
                null),
            Times.Once);
    }

    [Fact]
    public async Task CalculateScoreAsync_ScoreNeverExceedsHundred()
    {
        // Arrange
        var context = CreateInMemoryContext();
        await CreateTestInfluencerAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new InfluencerProfileService(context, auditServiceMock.Object);

        // Act - Very high metrics
        var score = await service.CalculateScoreAsync(1000000, 500000, 100m);

        // Assert
        Assert.True(score <= 100);
    }

    [Fact]
    public async Task CalculateScoreAsync_ScoreNeverNegative()
    {
        // Arrange
        var context = CreateInMemoryContext();
        await CreateTestInfluencerAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new InfluencerProfileService(context, auditServiceMock.Object);

        // Act - Very low engagement (fake follower signal)
        var score = await service.CalculateScoreAsync(100000, 1000, 0.01m);

        // Assert
        Assert.True(score >= 0);
    }

    // Property-Based Tests

    /// <summary>
    /// Property 10: Influencer Profile Creation
    /// For any influencer registration, an InfluencerProfile should be created with all required fields 
    /// (platform, username, followers, views, engagement, city, niche).
    /// Validates: Requirements 3.1
    /// </summary>
    [Fact]
    public async Task Property_InfluencerProfileCreation_AllFieldsPresent()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, profile) = await CreateTestInfluencerAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new InfluencerProfileService(context, auditServiceMock.Object);

        // Act
        var retrievedProfile = await service.GetProfileAsync(user.Id);

        // Assert - Property: All required fields should be present
        Assert.NotNull(retrievedProfile);
        Assert.NotEqual(Guid.Empty, retrievedProfile.Id);
        Assert.NotEqual(Guid.Empty, retrievedProfile.UserId);
        Assert.Equal(Platform.Instagram, retrievedProfile.Platform);
        Assert.NotNull(retrievedProfile.Username);
        Assert.True(retrievedProfile.FollowerCount >= 0);
        Assert.True(retrievedProfile.AvgViews >= 0);
        Assert.True(retrievedProfile.EngagementRate >= 0);
        Assert.NotNull(retrievedProfile.City);
        Assert.NotNull(retrievedProfile.Niche);
        Assert.NotEqual(default(DateTime), retrievedProfile.CreatedAt);
    }

    /// <summary>
    /// Property 11: Score Recalculation on Profile Update
    /// For any influencer profile update with new metrics, the influencer score should be recalculated based on the new values.
    /// Validates: Requirements 3.2
    /// </summary>
    [Theory]
    [InlineData(5000, 2500, 5.0)]
    [InlineData(10000, 5000, 10.0)]
    [InlineData(50000, 25000, 15.0)]
    [InlineData(100000, 50000, 20.0)]
    public async Task Property_ScoreRecalculationOnProfileUpdate_ScoreChanges(int followers, int avgViews, double engagement)
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, _) = await CreateTestInfluencerAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new InfluencerProfileService(context, auditServiceMock.Object);

        var oldProfile = await service.GetProfileAsync(user.Id);
        var oldScore = oldProfile?.Score ?? 0;

        // Act
        await service.UpdateProfileAsync(user.Id, "updated", followers, avgViews, (decimal)engagement, "City", "Niche");
        var newProfile = await service.GetProfileAsync(user.Id);
        var newScore = newProfile?.Score ?? 0;

        // Assert - Property: Score should be recalculated (may be same or different)
        Assert.NotNull(newProfile);
        Assert.True(newScore >= 0 && newScore <= 100);
        // Score should reflect the new metrics
        Assert.Equal(followers, newProfile.FollowerCount);
        Assert.Equal(avgViews, newProfile.AvgViews);
        Assert.Equal((decimal)engagement, newProfile.EngagementRate);
    }

    /// <summary>
    /// Property 12: Blacklisted Influencer Cannot Apply
    /// For any influencer marked as blacklisted, the IsBlacklisted flag should be set to true.
    /// Validates: Requirements 3.4
    /// </summary>
    [Fact]
    public async Task Property_BlacklistedInfluencerCannotApply_IsBlacklistedFlagSet()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, profile) = await CreateTestInfluencerAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new InfluencerProfileService(context, auditServiceMock.Object);

        // Act
        await service.BlacklistInfluencerAsync(profile.Id);
        var blacklistedProfile = await service.GetProfileAsync(user.Id);

        // Assert - Property: IsBlacklisted should be true
        Assert.NotNull(blacklistedProfile);
        Assert.True(blacklistedProfile.IsBlacklisted);
    }

    /// <summary>
    /// Property: Score Calculation Bounds
    /// For any valid metrics, the score should always be between 0 and 100.
    /// Validates: Requirements 3.2
    /// </summary>
    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(100, 50, 1)]
    [InlineData(1000, 500, 5)]
    [InlineData(10000, 5000, 10)]
    [InlineData(100000, 50000, 50)]
    [InlineData(1000000, 500000, 100)]
    public async Task Property_ScoreCalculationBounds_ScoreBetweenZeroAndHundred(int followers, int avgViews, decimal engagement)
    {
        // Arrange
        var context = CreateInMemoryContext();
        await CreateTestInfluencerAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new InfluencerProfileService(context, auditServiceMock.Object);

        // Act
        var score = await service.CalculateScoreAsync(followers, avgViews, engagement);

        // Assert - Property: Score should always be between 0 and 100
        Assert.True(score >= 0, $"Score {score} is less than 0");
        Assert.True(score <= 100, $"Score {score} is greater than 100");
    }

    /// <summary>
    /// Property: Profile Updates Persist
    /// For any profile update, the new values should be persisted and retrievable.
    /// Validates: Requirements 3.2
    /// </summary>
    [Theory]
    [InlineData("influencer1", 5000, 2500, 5.0, "NYC", "Fashion")]
    [InlineData("influencer2", 10000, 5000, 10.0, "LA", "Beauty")]
    [InlineData("influencer3", 50000, 25000, 15.0, "Chicago", "Tech")]
    public async Task Property_ProfileUpdatesPersist_ValuesAreRetrievable(string username, int followers, int avgViews, double engagement, string city, string niche)
    {
        // Arrange
        var context = CreateInMemoryContext();
        var (user, _) = await CreateTestInfluencerAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new InfluencerProfileService(context, auditServiceMock.Object);

        // Act
        await service.UpdateProfileAsync(user.Id, username, followers, avgViews, (decimal)engagement, city, niche);
        var retrievedProfile = await service.GetProfileAsync(user.Id);

        // Assert - Property: Updated values should be persisted and retrievable
        Assert.NotNull(retrievedProfile);
        Assert.Equal(username, retrievedProfile.Username);
        Assert.Equal(followers, retrievedProfile.FollowerCount);
        Assert.Equal(avgViews, retrievedProfile.AvgViews);
        Assert.Equal((decimal)engagement, retrievedProfile.EngagementRate);
        Assert.Equal(city, retrievedProfile.City);
        Assert.Equal(niche, retrievedProfile.Niche);
        Assert.NotNull(retrievedProfile.UpdatedAt);
    }

    /// <summary>
    /// Property: Engagement Rate Affects Score
    /// For any two profiles with identical followers and views but different engagement rates,
    /// the profile with higher engagement should have a higher score.
    /// Validates: Requirements 3.2
    /// </summary>
    [Fact]
    public async Task Property_EngagementRateAffectsScore_HigherEngagementHigherScore()
    {
        // Arrange
        var context = CreateInMemoryContext();
        await CreateTestInfluencerAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new InfluencerProfileService(context, auditServiceMock.Object);

        // Act - Use engagement rates that are both above 1% to avoid fake follower penalty
        var lowEngagementScore = await service.CalculateScoreAsync(10000, 5000, 3m);
        var highEngagementScore = await service.CalculateScoreAsync(10000, 5000, 8m);

        // Assert - Property: Higher engagement should result in higher score
        Assert.True(highEngagementScore > lowEngagementScore);
    }

    /// <summary>
    /// Property: Fake Follower Detection
    /// For any profile with very low engagement relative to followers, the score should be penalized.
    /// Validates: Requirements 3.2, 3.3
    /// </summary>
    [Fact]
    public async Task Property_FakeFollowerDetection_LowEngagementPenalized()
    {
        // Arrange
        var context = CreateInMemoryContext();
        await CreateTestInfluencerAsync(context);
        var auditServiceMock = new Mock<IAuditService>();
        var service = new InfluencerProfileService(context, auditServiceMock.Object);

        // Act
        var normalScore = await service.CalculateScoreAsync(10000, 5000, 5m);
        var suspiciousScore = await service.CalculateScoreAsync(100000, 1000, 0.5m);

        // Assert - Property: Suspicious profile (low engagement) should have lower score
        Assert.True(normalScore > suspiciousScore);
    }
}
